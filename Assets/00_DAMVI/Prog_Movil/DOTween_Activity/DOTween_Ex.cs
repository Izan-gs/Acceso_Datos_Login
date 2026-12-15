using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DOTween_Ex : MonoBehaviour
{
    #region Inspector Fields

    [Header("Scenario 1: Elevated Jump")]
    [SerializeField] private Transform jumpCube;
    [SerializeField] private Transform targetPlatform;

    [Header("Scenario 2: Two-Cube Sequence")]
    [SerializeField] private Transform cubeA;
    [SerializeField] private Transform cubeB;

    [Header("User Interface (UI)")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button resetButton;

    #endregion

    #region Private State

    // Camera state
    private Transform mainCam;
    private Vector3 initialCamPos;

    // Initial transforms and colors for resetting
    private Vector3 initialJumpPos;
    private Vector3 initialPlatformPos;
    private Color initialJumpColor;
    private Renderer jumpRenderer;

    private Vector3 initialPosA;
    private Vector3 initialPosB;
    private Color initialColorA;
    private Color initialColorB;
    private Renderer rendererA;
    private Renderer rendererB;

    // Active DOTween sequences
    private Sequence scenario1Sequence;
    private Sequence scenario2Sequence;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        CacheInitialStates();
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(StartSimulations);
        resetButton.onClick.AddListener(ResetSimulations);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(StartSimulations);
        resetButton.onClick.RemoveListener(ResetSimulations);
    }

    private void CacheInitialStates()
    {
        // Camera state
        mainCam = Camera.main.transform;
        initialCamPos = mainCam.position;

        // Scenario 1 state
        initialJumpPos = jumpCube.position;
        initialPlatformPos = targetPlatform.position;
        jumpRenderer = jumpCube.GetComponent<Renderer>();
        initialJumpColor = jumpRenderer.material.color;

        // Scenario 2 state
        initialPosA = cubeA.position;
        initialPosB = cubeB.position;
        rendererA = cubeA.GetComponent<Renderer>();
        rendererB = cubeB.GetComponent<Renderer>();
        initialColorA = rendererA.material.color;
        initialColorB = rendererB.material.color;
    }

    #endregion

    #region Simulation Control

    public void StartSimulations()
    {
        // Prevent overlapping tweens if Play is clicked multiple times
        ResetSimulations();

        PlayScenario1();
        PlayScenario2();
    }

    public void ResetSimulations()
    {
        // Kill active sequences and restore normal time flow
        scenario1Sequence?.Kill();
        scenario2Sequence?.Kill();
        Time.timeScale = 1f;

        // Reset Camera
        mainCam.DOKill();
        mainCam.position = initialCamPos;

        // Reset Scenario 1 objects
        ResetTransformAndMaterial(jumpCube, initialJumpPos, jumpRenderer, initialJumpColor);
        targetPlatform.DOKill();
        targetPlatform.position = initialPlatformPos;

        // Reset Scenario 2 objects
        ResetTransformAndMaterial(cubeA, initialPosA, rendererA, initialColorA);
        ResetTransformAndMaterial(cubeB, initialPosB, rendererB, initialColorB);
    }

    private void ResetTransformAndMaterial(Transform target, Vector3 startPos, Renderer rend, Color startColor)
    {
        target.DOKill();
        target.position = startPos;
        target.rotation = Quaternion.identity;
        target.localScale = Vector3.one;
        rend.material.color = startColor;
    }

    #endregion

    #region Scenario 1: DOJump + UX Polish

    private void PlayScenario1()
    {
        scenario1Sequence = DOTween.Sequence();

        // 1. TELEGRAPH (Anticipation): Crouch down and build tension before jumping
        scenario1Sequence.Append(jumpCube.DOScale(new Vector3(1.35f, 0.55f, 1.35f), 0.4f).SetEase(Ease.InBack));
        scenario1Sequence.Join(jumpCube.DOMoveY(initialJumpPos.y - 0.22f, 0.4f).SetEase(Ease.InCirc));

        // 2. STRETCH & JUMP: Elongate mid-air while jumping to the elevated platform
        Vector3 landingPoint = targetPlatform.position + new Vector3(0f, 0.75f, 0f);
        scenario1Sequence.Append(jumpCube.DOScale(new Vector3(0.7f, 1.45f, 0.7f), 0.2f).SetEase(Ease.OutExpo));
        scenario1Sequence.Join(jumpCube.DOJump(landingPoint, jumpPower: 2.6f, numJumps: 1, duration: 0.75f).SetEase(Ease.InOutQuad));

        // 3. SQUASH, COLOR FLASH & PLATFORM IMPACT: React to landing weight with Ease.OutBounce
        scenario1Sequence.Append(jumpCube.DOScale(new Vector3(1.4f, 0.6f, 1.4f), 0.15f));
        scenario1Sequence.Join(jumpRenderer.material.DOColor(Color.yellow, 0.15f));
        scenario1Sequence.Join(targetPlatform.DOPunchPosition(new Vector3(0f, -0.35f, 0f), 0.45f, vibrato: 8, elasticity: 0.6f));

        // 4. RECOVERY & VICTORY BOUNCE: Snap back to original shape with bouncy easing
        scenario1Sequence.Append(jumpCube.DOScale(Vector3.one, 0.45f).SetEase(Ease.OutBounce));
        scenario1Sequence.Join(jumpRenderer.material.DOColor(initialJumpColor, 0.3f));
    }

    #endregion

    #region Scenario 2: 2-Cube Sequence (11 Actions + Finish Him)

    private void PlayScenario2()
    {
        scenario2Sequence = DOTween.Sequence();

        // ACTION 1 (Append): Cube A vibrates as a visual telegraph before charging
        scenario2Sequence.Append(cubeA.DOShakePosition(0.45f, strength: new Vector3(0.25f, 0f, 0f), vibrato: 25));

        // ACTION 2 (Append + Join): Cube A dashes aggressively using Ease.InBack while spinning
        Vector3 impactPoint = initialPosB - new Vector3(1.05f, 0f, 0f);
        scenario2Sequence.Append(cubeA.DOMove(impactPoint, 0.45f).SetEase(Ease.InBack));
        scenario2Sequence.Join(cubeA.DORotate(new Vector3(0f, 360f, 0f), 0.45f, RotateMode.FastBeyond360).SetEase(Ease.InOutExpo));

        // ACTION 3 (Callback): TIME DILATION (Hit-stop) at the exact moment of impact
        scenario2Sequence.AppendCallback(() =>
        {
            Time.timeScale = 0.2f;
            DOVirtual.DelayedCall(0.15f, () => Time.timeScale = 1f, ignoreTimeScale: true);
        });

        // ACTION 4 (Append + Join): Cube B flashes white, squashes, and gets knocked back
        Vector3 knockbackPos = initialPosB + new Vector3(1.8f, 0f, 0f);
        scenario2Sequence.Append(rendererB.material.DOColor(Color.white, 0.1f));
        scenario2Sequence.Join(cubeB.DOScale(new Vector3(0.6f, 1.4f, 1f), 0.15f));
        scenario2Sequence.Join(cubeB.DOJump(knockbackPos, jumpPower: 1.9f, numJumps: 2, duration: 0.9f).SetEase(Ease.OutFlash));

        // ACTION 5 (Append + Join): Cube B recovers its shape with Ease.OutElastic and fades back to original color
        scenario2Sequence.Append(cubeB.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutElastic));
        scenario2Sequence.Join(rendererB.material.DOColor(initialColorB, 0.35f));

        // ACTION 6 (Append + Join): Cube A jumps back to its starting spot with a bouncy landing
        scenario2Sequence.Append(cubeA.DOJump(initialPosA, jumpPower: 1.3f, numJumps: 2, duration: 0.85f).SetEase(Ease.OutBounce));
        scenario2Sequence.Join(cubeA.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), 0.5f));

        // ACTION 7 (Append): Cube B slides smoothly back to its original position
        scenario2Sequence.Append(cubeB.DOMove(initialPosB, 0.5f).SetEase(Ease.InOutExpo));

        // ACTION 8 (Append + Join): Cube B lunges forward to punch Cube A, and Cube A shakes on impact
        Vector3 punchDirection = (initialPosA - initialPosB).normalized * 2.1f;
        scenario2Sequence.Append(cubeB.DOPunchPosition(punchDirection, duration: 0.45f, vibrato: 4, elasticity: 0.5f));
        scenario2Sequence.Join(cubeA.DOShakePosition(duration: 0.5f, strength: new Vector3(0.35f, 0f, 0f), vibrato: 25).SetDelay(0.1f));
        scenario2Sequence.Join(rendererA.material.DOColor(Color.red, 0.75f));
        scenario2Sequence.Append(rendererA.material.DOColor(initialColorA, 0.22f));

        // ACTION 9 (Append + Join): FINISH HIM - Camera zooms in on Scenario 2 while Cube A powers up
        Vector3 midPoint = (initialPosA + initialPosB) * 0.5f;
        Vector3 zoomCamPos = new Vector3(midPoint.x, initialCamPos.y - 1f, initialCamPos.z + 4.5f);
        scenario2Sequence.Append(mainCam.DOMove(zoomCamPos, 0.65f).SetEase(Ease.OutQuart));
        scenario2Sequence.Join(cubeA.DOScale(new Vector3(1.3f, 1.3f, 1.3f), 0.65f).SetEase(Ease.OutBack));
        scenario2Sequence.Join(rendererA.material.DOColor(new Color(1f, 0.6f, 0f), 0.65f)); // Orange power-up glow

        // ACTION 10 (Append + Join): Cube A delivers the final blow, launching Cube B completely off-screen
        Vector3 offScreenPos = initialPosB + new Vector3(16f, 9f, 0f);
        scenario2Sequence.Append(cubeA.DOMove(impactPoint, 0.22f).SetEase(Ease.InExpo));
        scenario2Sequence.Append(cubeB.DOMove(offScreenPos, 0.7f).SetEase(Ease.OutQuad));
        scenario2Sequence.Join(cubeB.DORotate(new Vector3(0f, 0f, -720f), 0.7f, RotateMode.FastBeyond360));
        scenario2Sequence.Join(rendererB.material.DOColor(Color.white, 0.1f));

        // ACTION 11 (Append + Join): Cube A returns to its spot and restores size/color while Camera zooms back out
        scenario2Sequence.Append(cubeA.DOMove(initialPosA, 0.6f).SetEase(Ease.InOutQuad));
        scenario2Sequence.Join(cubeA.DOScale(Vector3.one, 0.4f));
        scenario2Sequence.Join(rendererA.material.DOColor(initialColorA, 0.4f));
        scenario2Sequence.Join(mainCam.DOMove(initialCamPos, 0.75f).SetEase(Ease.InOutQuad));

        scenario2Sequence.OnComplete(() => { Debug.Log("Funciona"); });
    }

    #endregion
}
