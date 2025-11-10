using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GridFadeController : MonoBehaviour
{
    // Singleton
    public static GridFadeController Instance { get; private set; }

    [Header("Fade Settings")]
    [SerializeField] private Material fadeMaterial;
    [SerializeField] private float fadeDuration = 2.0f;

    [Header("Events")]
    public UnityEvent OnFadeOutStart;
    public UnityEvent OnFadeOutEnd;
    public UnityEvent OnFadeInStart;
    public UnityEvent OnFadeInEnd;

    private float fadeTime = 0f;
    private bool fadingOut = false;
    private bool fadingIn = false;
    private bool isTransitioning = false;
    private string sceneToLoad = "";

    void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (fadingOut)
        {
            fadeTime += Time.deltaTime / fadeDuration;
            fadeMaterial.SetFloat("_Fade", 1f - fadeTime);

            if (fadeTime >= 1f)
            {
                fadeMaterial.SetFloat("_Fade", 0f);
                fadingOut = false;
                OnFadeOutEnd?.Invoke();

                // Load scene if requested
                if (!string.IsNullOrEmpty(sceneToLoad))
                {
                    SceneManager.LoadScene(sceneToLoad);
                    sceneToLoad = "";
                }
            }
        }
        else if (fadingIn)
        {
            fadeTime += Time.deltaTime / fadeDuration;
            fadeMaterial.SetFloat("_Fade", fadeTime);

            if (fadeTime >= 1f)
            {
                fadeMaterial.SetFloat("_Fade", 1f);
                fadingIn = false;
                isTransitioning = false;
                OnFadeInEnd?.Invoke();
            }
        }

        //// Test input (Space key for fade out only)
        //if (Input.GetKeyDown(KeyCode.Space) && !isTransitioning)
        //{
        //    StartFadeOut();
        //}
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Start fade-in when new scene is loaded
        if (isTransitioning)
        {
            StartFadeIn();
        }
    }

    public void StartFadeOut()
    {
        if (isTransitioning) return;

        isTransitioning = true;
        fadeTime = 0f;
        fadingOut = true;
        fadingIn = false;
        OnFadeOutStart?.Invoke();
    }

    public void StartFadeIn()
    {
        if (!isTransitioning) return;

        fadeTime = 0f;
        fadingIn = true;
        fadingOut = false;
        fadeMaterial.SetFloat("_Fade", 0f);
        OnFadeInStart?.Invoke();
    }

    /// <summary>
    /// Fade out, then load the specified scene, then fade in
    /// </summary>
    public void FadeOutAndLoadScene(string sceneName)
    {
        if (isTransitioning) return;

        sceneToLoad = sceneName;
        StartFadeOut();
    }

    /// <summary>
    /// Returns true if currently transitioning (input should be blocked)
    /// </summary>
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}
