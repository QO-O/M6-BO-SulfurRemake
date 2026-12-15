using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using Color = UnityEngine.Color;


public class Pistol : MonoBehaviour
{
    public float fireRate = 0.1f;
    private float nextFire = 0f;

    public float DMG;
    public float range;

    public Camera firstPersonCam;

    private TrailRenderer activeTrail;
    private Vector3 trailStart;
    private Vector3 trailEnd;
    private float trailProgress;
    private float trailSpeed = 100f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }

        transform.Rotate(0, 50f * Time.deltaTime, 0);

        UpdateTrail();
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(firstPersonCam.transform.position, firstPersonCam.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);

            PlayTrail(firstPersonCam.transform.position, hit.point, hit);

            if (hit.collider != null && hit.transform.gameObject.CompareTag("Enemy"))
            {
               // hit.transform.gameObject.GetComponent<Enemy>().TakeDamage(damage,range)
            }
        }
    }

    private TrailRenderer CreateTrail()
    {
        GameObject instance = new GameObject("Bullet Trail");

        TrailRenderer trail = instance.AddComponent<TrailRenderer>();

        Gradient gradient = new Gradient();


        gradient.SetKeys(
            new GradientColorKey[]
            {
        new GradientColorKey(Color.white, 0f),
        new GradientColorKey(Color.red, 1f)
            },
            new GradientAlphaKey[]
            {
        new GradientAlphaKey(1f, 0f),
        new GradientAlphaKey(0f, 1f)
            }
        );
        //trail.startColor = Color.yellow;
        //trail.endColor = Color.white;
        trail.colorGradient = gradient;
        trail.startWidth = 0.10f;
        trail.endWidth = 0.04f;

        trail.time = 0.05f;
        trail.minVertexDistance = 0.01f;
        trail.numCapVertices = 2;
        trail.numCornerVertices = 2;

        trail.material = new Material(Shader.Find("Sprites/Default"));

        return trail;
    }

    private void PlayTrail(Vector3 StartPoint,Vector3 EndPoint, RaycastHit Hit)
    {
        TrailRenderer newTrail = CreateTrail();

        activeTrail = newTrail;

        trailStart = StartPoint;
        trailEnd = EndPoint;
        trailProgress = 0f;

        activeTrail.transform.position = trailStart;
    }

    private void UpdateTrail()
    {
        if (activeTrail == null)
            return;

        float distance = Vector3.Distance(trailStart, trailEnd);

        if (distance <= 0.001f)
        {
            activeTrail.transform.position = trailEnd;
            activeTrail.emitting = false;
            activeTrail = null;
            return;
        }

        trailProgress += (trailSpeed * Time.deltaTime) / distance;

        activeTrail.transform.position = Vector3.Lerp(trailStart, trailEnd, Mathf.Clamp01(trailProgress));

        if (trailProgress >= 1f)
        {
            activeTrail.emitting = true;

            Destroy(activeTrail.gameObject, activeTrail.time);

            activeTrail = null;
        }
    }
}