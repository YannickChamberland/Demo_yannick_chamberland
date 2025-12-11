using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effet : MonoBehaviour
{
    //Particules
    public Transform[] particules1; 
    public Transform[] particules2; 

    public float vitesseSuivi = 5f;   

    public Camera cam;

    private Vector3 positionSouris;

    void Start()
    {
        // Utiliser la caméra principale si non assignée
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    void Update()
    {
        if (cam == null) return;

        // Obtenir la position de la souris
        positionSouris = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));

        // Déplacer les particules 
        if (particules1 != null && particules1.Length > 0)
        {
            DeplacerParticules(particules1, vitesseSuivi);
        }

    
        if (particules2 != null && particules2.Length > 0)
        {
            DeplacerParticules(particules2, vitesseSuivi * 0.7f);
        }
    }

    void DeplacerParticules(Transform[] particules, float vitesse)
    {
        foreach (Transform particule in particules)
        {
            if (particule == null) continue;

            // Calcule la direction vers la souris
            Vector3 direction = (positionSouris - particule.position).normalized;

            
            particule.position = Vector3.Lerp(particule.position, positionSouris, vitesse * Time.deltaTime);

            
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                particule.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}