using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class FishAI : MonoBehaviour
{
    [SerializeField] private Vector2 startPos;
    [SerializeField] private bool isFlipped = false;
    [SerializeField] private float speed = 0;
    [SerializeField] private float speedDown = 5;

    [Header("[0] = minimum, [1] = maximum")]
    public float[] speedRange = new float[2]{2f, 5.5f};
    [Header("(multiplier!!!) [0] = minimum, [1] = maximum")]
    public float[] sizeRange = new float[2]{0.9f, 1.1f};
    private int flipFactor;
    private bool isDead = false;

    [Header("world border x posses")]
    public float[] worldBorder = new float[2];

    [Header("stats vand de vis")]
    [SerializeField] private FishStats fishStats;

    [SerializeField] private Material[] rarityMaterials = new Material[3];
    [SerializeField] private MeshRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //bepaald start pos
        startPos = new Vector3(
            Random.Range(20f, 1900f),
            1000f,
            transform.position.z
        );

        //willekeurige snelheid, wany niet alle vissen zijn even snel!
        speed = Random.Range(
            speedRange[0],
            speedRange[1]
        );


        //BEETJE willekeurige grootte hha
        Vector3 curScale = transform.localScale;

        float scaleFactor = Random.Range(
            sizeRange[0],
            sizeRange[1]
        );

        transform.localScale = curScale * scaleFactor;

        transform.position = startPos;

        fishStats.weight = scaleFactor * Random.Range(0.8f, 1.3f);
        fishStats.rarity = GenerateRarityNumber(0f, 10f);

        if(fishStats.rarity < 3)
        {
            spriteRenderer.material = rarityMaterials[0];
        }else if(fishStats.rarity < 6)
        {
            spriteRenderer.material = rarityMaterials[1];
        }
        else
        {
            spriteRenderer.material = rarityMaterials[2];
        }

        //check of de vis aan de ene kant staat en dan uhh spiegel that thang
        if(startPos.x > (20f + 1900f) / 2 && Random.Range(0, 10) > 3)
        {
            Vector3 s = transform.localScale;

            //flip
            transform.localScale = new Vector3(
                -s.x,
                s.y,
                s.z
            );

            isFlipped = true;
            flipFactor = -1;
        }
        else
        {
            flipFactor = 1;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(isDead) return;
        //animatie soort dinges!
        float angle = Mathf.Sin(Time.time * 10f) * 5f;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);

        //die ene flip factor zorgt voor goede bewegin!
        transform.position -= Vector3.up * speedDown + Vector3.left * speed * flipFactor;

        float Tx = transform.position.x;

        //laat ze bouncen
        if(Tx >= worldBorder[1])
        {
            isFlipped = true;
            flipFactor = -1;

            Vector3 s = transform.localScale;
            //flip

            transform.localScale = new Vector3(
                -s.x,
                s.y,
                s.z
            );
        }

        if(Tx <= worldBorder[0])
        {
            isFlipped = false;
            flipFactor = 1;
        }


        //zorgt ervoor dat ie dood wordt gemaakt als hij aan de onderkant zit
        if(transform.position.y <= -500)
        {
            Destroy(gameObject);
        }
    }

    //vis wordt... gevangen.......
    private void OnTriggerEnter(Collider other) {
        Debug.Log("fish found yaaay");

        if(!FishGameManager.Instance.isGameActive) return;

        if (other.gameObject.CompareTag("HookCollider"))
        {
            isDead = true;
            FishGameManager.Instance.FishCaught();

            StartCoroutine(FishDie());
        }
    }

    private IEnumerator FishDie()
    {
        FishGameManager.Instance.fishCaughtStats.Add(fishStats);

        if (isFlipped)
        {
            //yup yup yup yup het is gefixed yup yup
            //wat een mooie code jajaja
        }
        
        // transform.Rotate(0f, 0f, 180f);

        // for(int i = 0; i < 50; i++)
        // {
        //     transform.position += Vector3.up * 20f;
        //     yield return new WaitForFixedUpdate();
        // }

        yield return new WaitForSeconds(0.2f);

        Destroy(gameObject);
    }

    //idk ik kan geen naam bedenken
    private float ding = 3f; 
    private float GenerateRarityNumber(float min, float max)
    {
        float r = Mathf.Pow(UnityEngine.Random.value, ding);
        return min + (int)(r * (max - min + 1));
    }
}

