using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{
    //Line renderer
    LineRenderer lr;
    public List<Transform> Positions = new List<Transform>();

    //Section Animation
    public float animationDuration = 2f;
    public AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public bool playOnStart = false;
    public bool loop = false;

    //Section étoile
    public GameObject starPrefab;
    public KeyCode addStarKey = KeyCode.Space;
    public float spawnRadius = 5f;
    public bool randomPosition = true;
    public Vector3 fixedOffset = new Vector3(2, 0, 0);
    public bool randomStarColor = true;
    public Color[] starColors;

    //État animation
    private bool isAnimating = false; 
    private float currentProgress = 0f; 
    private int lastAnimatedSegment = -1; 

    void Start()
    {
        lr = GetComponent<LineRenderer>();

        //Lance l'animation s'il y a au moins 2 étoiles

        if (playOnStart && Positions.Count >= 2)
        {
            StartLineAnimation();
        }
    }

    void Update()
    {
        //Créer une étoile lorsqu'on appuie sur la touche
        if (Input.GetKeyDown(addStarKey))
        {
            AddNewStar();
        }

        if (Positions.Count < 1) return;

        // Met à jour le nombre d'étoile de la ligne
        
        lr.positionCount = Positions.Count;

        if (isAnimating)
        {
            AnimateLine();
        }
        else
        {
            // Affiche les positions des étoiles
            for (int i = 0; i < Positions.Count; i++)
            {
                if (Positions[i] != null)
                {
                    lr.SetPosition(i, Positions[i].position);
                }
            }
        }
    }

    void UpdateSegmentGradient(int startIndex, int endIndex)
    {
        if (startIndex < 0 || endIndex >= Positions.Count) return;

        // Récupére les couleurs des deux étoiles
        Color startColor = Color.white;
        Color endColor = Color.white;

        SpriteRenderer srStart = Positions[startIndex].GetComponent<SpriteRenderer>();
        if (srStart != null) startColor = srStart.color;

        SpriteRenderer srEnd = Positions[endIndex].GetComponent<SpriteRenderer>();
        if (srEnd != null) endColor = srEnd.color;

        
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
            new GradientColorKey(startColor, 0f),
            new GradientColorKey(endColor, 1f)
            },
            new GradientAlphaKey[] {
            new GradientAlphaKey(1f, 0f),
            new GradientAlphaKey(1f, 1f)
            }
        );

        lr.colorGradient = gradient;
    }

void AnimateLine()
{
    currentProgress += Time.deltaTime / animationDuration;

    if (currentProgress >= 1f)
    {
        currentProgress = 1f;
        isAnimating = false;
        lastAnimatedSegment = Positions.Count - 1;

        if (loop)
        {
            StartLineAnimation();
        }
    }
    
    //Applique la courbe
    float curvedProgress = animationCurve.Evaluate(currentProgress);

    int startSegment = Mathf.Max(0, lastAnimatedSegment);
    float segmentsToAnimate = (Positions.Count - 1) - startSegment;
    float visibleLength = startSegment + (curvedProgress * segmentsToAnimate);
    int completeSegments = Mathf.FloorToInt(visibleLength);
    float partialSegment = visibleLength - completeSegments;

    // Affiche les segments complétés
    for (int i = 0; i <= completeSegments && i < Positions.Count; i++)
    {
        if (Positions[i] != null)
        {
            lr.SetPosition(i, Positions[i].position);
        }
    }

    // Anime le segment et met le gradient entre les deux étoiles
    if (completeSegments + 1 < Positions.Count &&
        Positions[completeSegments] != null &&
        Positions[completeSegments + 1] != null)
    {
        
        UpdateSegmentGradient(completeSegments, completeSegments + 1);
        
        //Interpole la position des deux étoiles
        Vector3 startPos = Positions[completeSegments].position;
        Vector3 endPos = Positions[completeSegments + 1].position;
        Vector3 partialPos = Vector3.Lerp(startPos, endPos, partialSegment);

        lr.SetPosition(completeSegments + 1, partialPos);
    }

    // Affiche les étoiles suivantes
    for (int i = completeSegments + 2; i < Positions.Count; i++)
    {
        if (Positions[i] != null)
        {
            lr.SetPosition(i, Positions[i].position);
        }
    }
}


    void AddNewStar()
    {
        Vector3 newPosition;

        if (Positions.Count == 0)
        {
            newPosition = transform.position; //Première étoile et position du linerenderer
        }
        else
        {
            Vector3 lastPosition = Positions[Positions.Count - 1].position;

            if (randomPosition)
            {
                Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
                newPosition = lastPosition + new Vector3(randomCircle.x, randomCircle.y, 0);
            }
            else
            {
                newPosition = lastPosition + fixedOffset;
            }
        }

        //Créer une nouvelle étoile
        GameObject newStar = Instantiate(starPrefab, newPosition, Quaternion.identity);
        newStar.name = "Star_" + Positions.Count;

        //Donne couleur aléatoire 
        if (randomStarColor)
        {
            ApplyRandomColor(newStar);
        }

        Positions.Add(newStar.transform);

        if (Positions.Count >= 2)
        {
          
            StartLineAnimation();
        }

        Debug.Log($"Étoile ajoutée! Total: {Positions.Count}");

        if (Positions.Count >= 2)
        {
            StartLineAnimation();
            UpdateSegmentGradient(Positions.Count - 2, Positions.Count - 1);
        }

    }

    void ApplyRandomColor(GameObject star)
    {
        Color randomColor;

        if (starColors != null && starColors.Length > 0)
        {
            randomColor = starColors[Random.Range(0, starColors.Length)]; //Choisi une couleur a partir du tableau
            
            randomColor.a = 1f; //Alpha de la couleur
        }
        else
        {
            randomColor = new Color(Random.value, Random.value, Random.value, 1f); //Couleur aléatoire même si il n'y a pas de couleur dans le tableau 
        }

        //Applique la couleur
        SpriteRenderer spriteRenderer = star.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = randomColor;
        }

        Renderer renderer = star.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = randomColor;
        }

        UnityEngine.UI.Image image = star.GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.color = randomColor;
        }
    }

    public void StartLineAnimation()
    {
        // Mémorise le dernier segment avant de redémarrer
        lastAnimatedSegment = Mathf.Max(0, Positions.Count - 2);
        currentProgress = 0f;
        isAnimating = true;
    }

    public void StopLineAnimation()
    {
        isAnimating = false;
    }

    public void ResetLine()
    {
        currentProgress = 0f;
        isAnimating = false;
        lastAnimatedSegment = -1;
    }

    public void ClearAllStars()
    {
        foreach (Transform star in Positions)
        {
            if (star != null)
            {
                Destroy(star.gameObject);
            }
        }

        Positions.Clear();
        lr.positionCount = 0;
        lastAnimatedSegment = -1;
        ResetLine();
    }

    public void AddStarAtPosition(Vector3 position)
    {
        if (starPrefab == null) return;

        GameObject newStar = Instantiate(starPrefab, position, Quaternion.identity);
        newStar.name = "Star_" + Positions.Count;

        if (randomStarColor)
        {
            ApplyRandomColor(newStar);
        }

        Positions.Add(newStar.transform);

        if (Positions.Count >= 2)
        {
           
            StartLineAnimation();
        }
    }


}