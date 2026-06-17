using UnityEngine;

public class SecretRecipeEffect : MonoBehaviour
{
    [Header("Transformasi Domba")]
    [Tooltip("Masukkan Prefab Domba dari folder Project ke sini")]
    public GameObject sheepPrefab;

    [Header("Efek Visual")]
    [Tooltip("Masukkan prefab efek asap/ledakan kecil jika ada")]
    public GameObject smokeEffectPrefab;

    private void OnCollisionEnter(Collision collision)
    {
        // Cari apakah objek yang menabrak NPC adalah BeakerReceiver
        BeakerReceiver receiver = collision.gameObject.GetComponent<BeakerReceiver>();

        if (receiver != null)
        {
            // Panggil fungsi baru dari BeakerReceiver untuk cek apakah RamuanDomba sudah siap
            if (receiver.CheckIsSheepRecipeComplete())
            {
                Debug.Log("BOOM! NPC terkena Ramuan Domba dan berubah wujud!");
                TransformToSheep();

                // Hancurkan botol ramuan yang melempar
                Destroy(collision.gameObject);
            }
            else
            {
                Debug.Log("NPC ditabrak beaker, tapi isinya belum menjadi Ramuan Domba.");
            }
        }
    }

    private void TransformToSheep()
    {
        // 1. Munculkan efek asap di posisi NPC
        if (smokeEffectPrefab != null)
        {
            Instantiate(smokeEffectPrefab, transform.position, transform.rotation);
        }

        // 2. Munculkan si domba tepat di posisi NPC manusia
        if (sheepPrefab != null)
        {
            Instantiate(sheepPrefab, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogError("Prefab Domba belum dimasukkan ke slot Inspector NPC!");
        }

        // 3. Hilangkan NPC manusianya dari scene
        Destroy(gameObject);
    }
}