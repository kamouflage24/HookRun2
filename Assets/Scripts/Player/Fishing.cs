
using System.Net;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Data.Common;









public class Fishing : MonoBehaviour
{
    [Header("fishing elements")]
    public Transform fishingArea;
    public Transform caughtFishPoint;
    public GameObject BobberPrefab;
    public LineRenderer castIndicator;
    public Camera playerCamera;
    public BoatInventory boatInventory;
    public Transform boatDropPoint;
    public Transform oceanDropPoint;
   
    
    public float maxCastDistance = 20f;
    public float MaxChargeTime = 2f;
    public float minBiteDelay = 2f;
    public float maxBiteDelay = 5f;
    public float interactionDistance = 5f;

    private float chargeTimer = 0f;
    private bool isCharging = false;
    private bool canCast = true;
    private bool isReeling = false;
    private bool catchResolved = false;
    private bool bobberLanded = false;
    private bool biteReady = false;

    [Header("UI Elements")]
    public GameObject fishingUI;
    public RectTransform Needle;
    public RectTransform Bar;
    public RectTransform Target;
    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject castUI;
    [SerializeField] private Image castBar;
    [SerializeField] private TMP_Text DistanceText;

    [Header ("Choice")]
    [SerializeField] private GameObject catchChoiceUI;
    [SerializeField] private Button storeFishButton;
    [SerializeField] private Button releaseFishButton;
    
    [Header("Inspection")]
    [SerializeField] private TMP_Text InspectionText;

    [Header("Settings")]
    public float speed = 300f;

    private float barWidth;
    private float CastBarWidth;
    private float direction = 1f;
    private bool isActive = true;
    



    private GameObject activeBobber;
    private GameObject caughtFish;
    private Coroutine bitRoutine;
    private bool isInspectingCatch;
    // Update is called once per frame

    void Start(){
        SetCastUI(false);
        if(castBar != null)
        {
            RectTransform castBarRect = castBar.rectTransform;
            CastBarWidth = castBarRect.rect.width;
            castBar.fillAmount = 1f;
        }
        if(InspectionText != null)
        {
            InspectionText.gameObject.SetActive(false);
        }

        if(boatInventory == null && boatDropPoint != null){
            boatInventory = boatDropPoint.GetComponentInParent<BoatInventory>();

        }
        if(boatInventory == null)
        {
            boatInventory = FindObjectOfType<BoatInventory>();
        }

        if(fishingArea == null || fishingArea.GetComponent<FishingArea>() == null)
        {
            FishingArea availableArea = FindObjectOfType<FishingArea>();
            if(availableArea != null)
                fishingArea = availableArea.transform;
            
        }

        if(castIndicator != null){
            castIndicator.positionCount = 2;
            castIndicator.useWorldSpace = true;
            castIndicator.enabled = false;
        }
        if (fishingUI != null){
            fishingUI.SetActive(false);
        }
        if (catchChoiceUI != null)
        {
            catchChoiceUI.SetActive(false);
        }
        if(storeFishButton != null){
            storeFishButton.onClick.AddListener(DropCaughtFish);
        }
        if(releaseFishButton != null){
            releaseFishButton.onClick.AddListener(ReleaseCaughtFish);
        }
        if(Bar != null){
            barWidth = Bar.rect.width;
        }
        if(text != null){
            text.color = Color.green;
            text.fontSize = 36f;
            text.fontStyle = FontStyles.Bold;
        }
    }
    void Update()
    {
        if(HavenManager.Instance != null && HavenManager.Instance.IsInSafeHaven)
        {
            isCharging = false;
            chargeTimer = 0f;
            SetCastUI(false);
            if(castIndicator != null)
            {
                castIndicator.enabled = false;
            }
            if(activeBobber != null)
            {
                Reeling();
                canCast = true;
            }
            return;
        }
        HandleCasting();
        if(!isCharging && activeBobber != null && castIndicator != null){
            castIndicator.SetPosition(0, transform.position);
            Vector3 offset = activeBobber.transform.position - transform.position;

            castIndicator.SetPosition(1, activeBobber.transform.position);
        }
        if(biteReady){
            
           
            MoveIndicator();
            if(Input.GetKeyDown(KeyCode.R)){
                bool caught = EvaluateSkillCheck();
                if(caught){
                    bool fulfilledPufferRequest = ResolveCatch();
                    Reeling();
                    if (fulfilledPufferRequest)
                    {
                        FinishCatchChoice();
                    }
                }
            
            else
            {
                Reeling();
                canCast = true;
                
            }
            
        }
        }if(caughtFish != null && Input.GetKeyDown(KeyCode.Q))
        {
            HandleFish();
        }

        if(caughtFish != null && Input.GetKeyDown(KeyCode.F))
        {
            ToggleCatchInspection();
        }
        
        ShowCatchChoices();
        
    }
    void UpdateCastIndicator(float castDistance){
        if(castIndicator == null || fishingArea == null)
        {
            return;
        }
        
        Vector3 start = transform.position;
        Vector3 direction = playerCamera.transform.forward;
        castIndicator.SetPosition(0, start);
        castIndicator.SetPosition(1, start + direction * castDistance);

    }
    void HandleCasting()
    {
        if(!canCast) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isCharging = true;
            chargeTimer = 0f;
            SetCastUI(true);
            UpdateCastUI();
            if(castIndicator != null){
                castIndicator.enabled = true;
            }
        }
        if(isCharging && Input.GetKey(KeyCode.Space))
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Clamp(chargeTimer, 0f, MaxChargeTime);
            UpdateCastUI();
            UpdateCastIndicator(chargeTimer / MaxChargeTime * maxCastDistance);
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            isCharging = false;
            SetCastUI(false);
            CastLine();
            canCast = false;
        }
    }
    private void SetCastUI(bool visible)
    {
        if(castUI != null)
        {
            castUI.SetActive(visible);
        }
        else if(castBar != null)
        {
            castBar.gameObject.SetActive(visible);
        }
    }
    private float GetCastDistance()
    {
        return MaxChargeTime > 0f ? Mathf.Clamp01(chargeTimer / MaxChargeTime) : 1f;

    }
    private void UpdateCastUI()
    {
        float chargePercent = GetCastDistance();
        if(castBar != null)
        {
            RectTransform castBarRect = castBar.rectTransform;
            castBarRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CastBarWidth * chargePercent);
            
        }
        if(DistanceText != null)
        {
            DistanceText.text = $"Cast Distance: {chargePercent * maxCastDistance:0.0}m / {maxCastDistance:0.0}m";
        }
    }
    void CastLine()
    {
        catchResolved = false;
        bobberLanded = false;
        biteReady = false;

        float chargePercent = chargeTimer / MaxChargeTime;
        float castDistance = chargePercent * maxCastDistance;
        GameObject bobber = Instantiate(BobberPrefab, transform.position, Quaternion.identity);
        activeBobber = bobber;
        Bobber bobberScript = bobber.GetComponent<Bobber>();
        if(bobberScript != null){
            bobberScript.Landed += HandleBobberLanded;
        }
        if(castIndicator != null)
        {
            castIndicator.enabled = true;
        }
        Vector3 direction = playerCamera.transform.forward;
        Vector3 targetPos = transform.position + direction * castDistance;
        Rigidbody rb = bobber.GetComponent<Rigidbody>();
        if(rb != null)
        {
            Vector3 force = direction * castDistance * chargeTimer;
            rb.AddForce(force, ForceMode.Impulse);
        }
        else
        {
            bobber.transform.position = targetPos;
        }
    }
    private void ToggleCatchInspection()
    {
        if(InspectionText == null)
        {
            return;
        }

        isInspectingCatch = !isInspectingCatch;
        if (isInspectingCatch)
        {
            Fish fish = caughtFish.GetComponent<Fish>();
            if(fish == null)
            {
                Debug.LogError("The caught fish has no component.");
                isInspectingCatch = false;
                return;
            }

            string fishName = fish.gameObject.name.Replace("(Clone)", "").Trim();
            InspectionText.text = $"{fishName}\nSize: {fish.weight:0.0} kg\nValue: ${fish.price:0.00}";

        }
        InspectionText.gameObject.SetActive(isInspectingCatch);
    }

    private void HideCatchInspection()
    {
        isInspectingCatch = false;
        if(InspectionText != null)
        {
            InspectionText.gameObject.SetActive(false);
        }
    }
    public void DropCaughtFish()
    {
        if(caughtFish == null) return;
        HideCatchInspection();
        Fish fish = caughtFish.GetComponent<Fish>();
        if(fish != null && boatInventory != null)
            boatInventory.AddFish(fish);
        if(boatDropPoint != null){
        caughtFish.transform.SetParent(boatDropPoint, false);
        caughtFish.transform.localPosition = Vector3.zero;
        caughtFish.transform.localRotation = Quaternion.identity;
        }

        caughtFish = null;
        FinishCatchChoice();
    }
    public void ReleaseCaughtFish()
    {
        if(caughtFish != null)
        {
            HideCatchInspection();
            Transform releasePoint = oceanDropPoint != null ? oceanDropPoint : fishingArea;
            caughtFish.transform.SetParent(null);
            if(releasePoint != null)
            {
                caughtFish.transform.position = releasePoint.position;
            }
            caughtFish = null;
            FinishCatchChoice();
        }
    }
    private void HandleFish()
    {
        if(playerCamera == null || caughtFish == null) 
            return;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if(!Physics.Raycast(ray, out RaycastHit hit, interactionDistance)) 
            return;
        
        
            if (hit.collider != null && hit.collider.CompareTag("Boat"))
            {
                DropCaughtFish();
                Debug.Log("boat!!");
                return;
            }
            if (hit.collider != null && hit.collider.CompareTag("Water"))
            {
                ReleaseCaughtFish();
                Debug.Log("water!!");
            }
        
    }
    private void ShowCatchChoices()
    {
        if(catchChoiceUI == null)
        {
            return;
        }

        bool showChoices = false;
        if(caughtFish != null && playerCamera != null && Physics.Raycast(new Ray(playerCamera.transform.position, playerCamera.transform.forward), out RaycastHit hit, interactionDistance) && hit.collider != null)
        {
            showChoices = hit.collider.CompareTag("Boat") || hit.collider.CompareTag("Water");
        }
        catchChoiceUI.SetActive(showChoices);
    }
    private void FinishCatchChoice()
    {
        if(catchChoiceUI != null)
        {
            catchChoiceUI.SetActive(false);
        }
        canCast = true;
    }

    private void HandleBobberLanded(Collider hitCollider){
        if(bobberLanded || hitCollider == null || hitCollider.gameObject.name != "Water"){
            return;
        }
        bobberLanded = true;
        

        
        bitRoutine = StartCoroutine(StartBite());
        Debug.Log("Hit da water!!");
    }
    private IEnumerator StartBite(){
        float delay = Random.Range(minBiteDelay, maxBiteDelay);
        yield return new WaitForSeconds(delay);
        bitRoutine = null;
        if(activeBobber == null){
            yield break;
        }
        biteReady = true;
        
         if(fishingUI != null){
            fishingUI.SetActive(true);
         }
    }
    void Reeling(){
        if(bitRoutine != null)
        {
            StopCoroutine(bitRoutine);
            bitRoutine = null;
        }
        Bobber bobberScript = activeBobber != null ? activeBobber.GetComponent<Bobber>() : null;
        if(bobberScript != null){
            bobberScript.Landed -= HandleBobberLanded;
        }
        if(activeBobber != null)
            Destroy(activeBobber);

        activeBobber = null;
        canCast = false;
        isReeling = false;
        bobberLanded = false;
        biteReady = false;

        if(castIndicator != null)
            castIndicator.enabled = false;
        if(fishingUI != null)
            fishingUI.SetActive(false);
    }

    private bool ResolveCatch()
    {
        if (catchResolved)
        {
            return false;
        }
        catchResolved = true;
        text.text = "GID GUD!!!";

        FishingArea area = fishingArea != null ? fishingArea.GetComponent<FishingArea>() : null;
        GameObject fishPrefab = area != null ? area.GetRandomFishPrefab(boatInventory != null ? boatInventory.FishLuck : 0f) : null;
        if(fishPrefab == null || caughtFishPoint == null){
            return false;
        }
        if(caughtFish != null)
        {
            Destroy(caughtFish);
        }
        caughtFish = Instantiate(fishPrefab, caughtFishPoint.position, caughtFishPoint.rotation);
        caughtFish.transform.SetParent(caughtFishPoint, false);
        caughtFish.transform.localPosition = Vector3.zero;
        caughtFish.transform.localRotation = Quaternion.identity;

        PufferFish[] pufferFish = FindObjectsOfType<PufferFish>();
        foreach(PufferFish puffer in pufferFish)
        {
            if(puffer != null && puffer.CorrectCatch(caughtFish))
            {
                Destroy(caughtFish);
                caughtFish = null;
                return true;

            }
        }
        return false;
        
    }
    void MoveIndicator()
    {
        Needle.anchoredPosition += new Vector2(direction * speed * Time.deltaTime, 0);

        float halfWidth = barWidth / 6f;
        if(Needle.anchoredPosition.x >= halfWidth)
        {
            direction = -1f;
        }
        else if (Needle.anchoredPosition.x <= -halfWidth)
        {
            direction = 1f;
        }
    }
    bool EvaluateSkillCheck()
    {
        isActive = false;
        Vector3 needlePosition = Target.InverseTransformPoint(Needle.position);
        if(Target.rect.Contains(new Vector2(needlePosition.x, needlePosition.y)))
        {
            text.text = "FISH ON!!!";
            return true;
        }
            return false;
        
    }
}
