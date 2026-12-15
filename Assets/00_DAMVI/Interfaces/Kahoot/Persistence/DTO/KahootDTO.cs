using System;
using System.Collections.Generic;

[Serializable]
public class KahootDTO
{
    public string title;
    public List<KahootQuestionDTO> questions;
}

[Serializable]
public class KahootQuestionDTO
{
    public string statement;
    public List<string> answers;
    public int correctAnswerIndex;
    public float duration;
}