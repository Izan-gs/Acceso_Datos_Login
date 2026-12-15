using System;
using System.Data;
using Mono.Data.Sqlite;
using UnityEngine;

/// <summary>
/// Handles user persistence and authentication through SQLite.
/// This class does not manage UI or scene navigation.
/// 
/// Usamos Using en vez de .Close() + Dispose porque ya hace lo mismo, cada recurso se libera cunado
/// finaliza su trabajo, el ciclo de vida está gestionado.
/// 
/// Nuestro flujo es:
/// Registro: Crear conexión, abrir conexión, ejecutar INSERT, cerrar conexión
/// Inicio de sesión: Crear conexión, abrir conexión, ejecutar SELECT, verificar password, cerrra conexión
/// </summary>
public class UserDatabase
{
    private readonly IPathsManager _pathsManager;
    private readonly PasswordHasher _passwordHasher;

    private string _databasePath;
    private bool _isInitialized;

    private const string DatabaseFolder = "Database";
    private const string DatabaseFile = "Users.db";

    private const int MinimumPasswordLength = 8;

    public UserDatabase(IPathsManager pathsManager, PasswordHasher passwordHasher)
    {
        if (pathsManager == null)
        {
            throw new ArgumentNullException(nameof(pathsManager));
        }

        if (passwordHasher == null)
        {
            throw new ArgumentNullException(nameof(passwordHasher));
        }

        _pathsManager = pathsManager;
        _passwordHasher = passwordHasher;
    }




    // ---------------------------------------------------------
    // INITIALIZATION
    // ---------------------------------------------------------

    /// <summary>
    /// Obtain _databasePath, calls to create table and returns successfulness
    /// </summary>
    /// <returns></returns>
    public bool Initialize()
    {
        bool isSuccessful = false;
        _isInitialized = false;

        try
        {
            string basePath = Application.persistentDataPath;

            string folderPath = _pathsManager.GetSaveFolderPath(
                basePath,
                DatabaseFolder
            );

            _pathsManager.AssertDirectory(folderPath);

            _databasePath = _pathsManager.GetSaveFilePath(
                basePath,
                DatabaseFolder,
                DatabaseFile
            );

            CreateUsersTable();

            _isInitialized = true;
            isSuccessful = true;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }

        return isSuccessful;
    }

    private string GetConnectionString()
    {
        return $"URI=file:{_databasePath}";
    }

    private IDbConnection CreateConnection()
    {
        return new SqliteConnection(GetConnectionString());
    }

    private void CreateUsersTable()
    {
        using (IDbConnection connection = CreateConnection())
        {
            connection.Open();

            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    @"CREATE TABLE IF NOT EXISTS Users
                    (
                        UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL COLLATE NOCASE UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        PasswordSalt TEXT NOT NULL
                    );";

                command.ExecuteNonQuery();
            }
        }
    }




    // ---------------------------------------------------------
    // PARAMETERS
    // ---------------------------------------------------------

    /// <summary>
    /// Creates and adds a parameter compatible with the command provider.
    /// </summary>
    private void AddParameter(
        IDbCommand command,
        string parameterName,
        object value)
    {
        IDbDataParameter parameter = command.CreateParameter();

        parameter.ParameterName = parameterName;
        parameter.Value = value;

        command.Parameters.Add(parameter);
    }




    // ---------------------------------------------------------
    // REGISTRATION
    // ---------------------------------------------------------

    public RegisterResult RegisterUser(
        string username,
        string password
    )
    {
        RegisterResult result = RegisterResult.DatabaseError;

        if (_isInitialized)
        {
            string safeUsername = username?.Trim();

            if (!string.IsNullOrWhiteSpace(safeUsername) &&
                !string.IsNullOrEmpty(password) &&
                password.Length >= MinimumPasswordLength)
            {
                try
                {
                    using (IDbConnection connection = CreateConnection())
                    {
                        connection.Open();

                        bool usernameExists = UsernameExists(
                            connection,
                            safeUsername
                        );

                        if (usernameExists)
                        {
                            result = RegisterResult.UsernameAlreadyExists;
                        }
                        else
                        {
                            string passwordHash;
                            string passwordSalt;

                            _passwordHasher.CreatePasswordHash(
                                password,
                                out passwordHash,
                                out passwordSalt
                            );

                            using (IDbCommand command = connection.CreateCommand())
                            {
                                command.CommandText =
                                    @"INSERT INTO Users
                                    (Username, PasswordHash, PasswordSalt)
                                    VALUES
                                    (@username, @hash, @salt);";

                                AddParameter(command, "@username", safeUsername);
                                AddParameter(command, "@hash", passwordHash);
                                AddParameter(command, "@salt", passwordSalt);

                                command.ExecuteNonQuery();
                            }

                            result = RegisterResult.Success;
                        }
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    result = RegisterResult.DatabaseError;
                }
            }
            else
            {
                result = RegisterResult.InvalidData;
            }
        }

        return result;
    }

    private bool UsernameExists(IDbConnection connection, string username)
    {
        bool exists = false;

        using (IDbCommand command = connection.CreateCommand())
        {
            command.CommandText =
                "SELECT COUNT(*) FROM Users WHERE Username = @username;";

            AddParameter(command, "@username", username);

            long count = Convert.ToInt64(command.ExecuteScalar());

            exists = count > 0;
        }

        return exists;
    }




    // ---------------------------------------------------------
    // AUTHENTICATION
    // ---------------------------------------------------------

    public LoginResult AuthenticateUser(
        string username,
        string password,
        out int userId)
    {
        LoginResult result = LoginResult.DatabaseError;
        userId = -1;

        if (_isInitialized)
        {
            string safeUsername = username?.Trim();

            if (!string.IsNullOrWhiteSpace(safeUsername) &&
                !string.IsNullOrEmpty(password))
            {
                try
                {
                    using (IDbConnection connection = CreateConnection())
                    {
                        connection.Open();

                        using (IDbCommand command = connection.CreateCommand())
                        {
                            command.CommandText =
                                @"SELECT UserID, PasswordHash, PasswordSalt
                                FROM Users
                                WHERE Username = @username;";

                            AddParameter(command, "@username", safeUsername);

                            using (IDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int storedUserId = Convert.ToInt32(
                                        reader["UserID"]
                                    );

                                    string storedHash = Convert.ToString(
                                        reader["PasswordHash"]
                                    );

                                    string storedSalt = Convert.ToString(
                                        reader["PasswordSalt"]
                                    );

                                    bool passwordIsValid =
                                        _passwordHasher.VerifyPassword(
                                            password,
                                            storedHash,
                                            storedSalt
                                        );

                                    if (passwordIsValid)
                                    {
                                        userId = storedUserId;
                                        result = LoginResult.Success;
                                    }
                                    else
                                    {
                                        result = LoginResult.IncorrectPassword;
                                    }
                                }
                                else
                                {
                                    result = LoginResult.UserNotFound;
                                }
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    result = LoginResult.DatabaseError;
                }
            }
            else
            {
                result = LoginResult.InvalidData;
            }
        }

        return result;
    }
}




// ---------------------------------------------------------
// OPERATION RESULTS
// ---------------------------------------------------------

public enum RegisterResult
{
    Success,
    UsernameAlreadyExists,
    InvalidData,
    DatabaseError
}

public enum LoginResult
{
    Success,
    UserNotFound,
    IncorrectPassword,
    InvalidData,
    DatabaseError
}
