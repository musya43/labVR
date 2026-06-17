using UnityEngine;
using TMPro;

public class LabSafetyZone : MonoBehaviour
{
    [Header("UI Peringatan / Panduan")]
    [SerializeField] private GameObject warningCanvas;
    [SerializeField] private TextMeshProUGUI warningText;

    [Header("Pengaturan Posisi Text HUD")]
    [SerializeField] private float jarakDariMata = 1.5f;
    [SerializeField] private float tinggiDariMata = 0.2f;

    [Header("Daftar APD di Tubuh yang Harus Dicek")]
    [SerializeField] private GameObject jasLab;
    [SerializeField] private GameObject kacamata;
    [SerializeField] private GameObject masker;
    [SerializeField] private GameObject sarungTanganKanan;
    [SerializeField] private GameObject sarungTanganKiri;

    [Header("Teks APD")]
    [SerializeField] private string textBelumLengkap = "⚠️ APD BELUM LENGKAP! Gunakan jas lab, kacamata, masker, dan sarung tangan terlebih dahulu.";
    [SerializeField] private string textSudahLengkap = "✅ APD LENGKAP. Silakan ikuti panduan praktikum.";
    [SerializeField] private Color warnaBelumLengkap = Color.red;
    [SerializeField] private Color warnaSudahLengkap = Color.green;

    [Header("Teks Panduan Praktikum")]
    [SerializeField] private string stepBukaBukuResep = "📖 Langkah 1: Buka buku resep terlebih dahulu.";
    [SerializeField] private string stepLetakkanBeaker = "🧪 Langkah 2: Letakkan beaker besar di boiling stand.";
    [SerializeField] private string stepAmbilDuaCairan = "⚗️ Langkah 3: Ambil dua cairan dari rak bahan kimia.";
    [SerializeField] private string stepTuangkanCairan = "💧 Langkah 4: Tuangkan cairan ke beaker besar.";
    [SerializeField] private string stepSelesai = "✅ Praktikum selesai. Reaksi berhasil dilakukan.";

    [Header("Warna Panduan")]
    [SerializeField] private Color warnaPanduan = Color.white;
    [SerializeField] private Color warnaSelesai = Color.green;

    private Transform playerCameraTransform;
    private bool playerDiDalamArea = false;
    private bool apdLengkap = false;

    private enum GuideStep
    {
        BukaBukuResep,
        LetakkanBeakerBesar,
        AmbilDuaCairan,
        TuangkanCairan,
        Selesai
    }

    private GuideStep currentGuideStep = GuideStep.BukaBukuResep;

    private void Awake()
    {
        if (warningCanvas != null)
        {
            warningCanvas.SetActive(false);
        }

        BoxCollider collider = GetComponent<BoxCollider>();

        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 1f, 0f);
            collider.size = new Vector3(3f, 2f, 3f);
        }

        collider.isTrigger = true;
    }

    private void Start()
    {
        Camera mainCam = Camera.main;

        if (mainCam != null)
        {
            playerCameraTransform = mainCam.transform;

            if (mainCam.GetComponent<Rigidbody>() == null)
            {
                Rigidbody rb = mainCam.gameObject.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            if (mainCam.GetComponent<Collider>() == null)
            {
                SphereCollider sc = mainCam.gameObject.AddComponent<SphereCollider>();
                sc.isTrigger = true;
                sc.radius = 0.3f;
            }
        }
    }

    private void Update()
    {
        UpdateCanvasPosition();

        if (playerDiDalamArea)
        {
            PeriksaKepatuhanAPD();

            if (apdLengkap)
            {
                TampilkanPanduanSaatIni();
            }
            else
            {
                TampilkanPeringatanAPD();
            }
        }
    }

    private void UpdateCanvasPosition()
    {
        if (warningCanvas != null && warningCanvas.activeSelf && playerCameraTransform != null)
        {
            Vector3 posisiDepanMata =
                playerCameraTransform.position +
                (playerCameraTransform.forward * jarakDariMata) +
                (playerCameraTransform.up * tinggiDariMata);

            warningCanvas.transform.position = posisiDepanMata;
            warningCanvas.transform.rotation =
                Quaternion.LookRotation(warningCanvas.transform.position - playerCameraTransform.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
        {
            playerDiDalamArea = true;
            ResetPanduanPraktikum();

            if (warningCanvas != null)
            {
                warningCanvas.SetActive(true);
            }

            PeriksaKepatuhanAPD();

            if (apdLengkap)
            {
                TampilkanPanduanSaatIni();
            }
            else
            {
                TampilkanPeringatanAPD();
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (IsPlayer(other))
        {
            playerDiDalamArea = true;

            if (warningCanvas != null && !warningCanvas.activeSelf)
            {
                warningCanvas.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
        {
            playerDiDalamArea = false;
            ResetPanduanPraktikum();

            if (warningCanvas != null)
            {
                warningCanvas.SetActive(false);
            }
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponent<Camera>() != null ||
               other.CompareTag("Player") ||
               other.CompareTag("MainCamera");
    }

    private void PeriksaKepatuhanAPD()
    {
        bool isJasOk = (jasLab != null) ? jasLab.activeSelf : true;
        bool isKacamataOk = (kacamata != null) ? kacamata.activeSelf : true;
        bool isMaskerOk = (masker != null) ? masker.activeSelf : true;
        bool isTanganKananOk = (sarungTanganKanan != null) ? sarungTanganKanan.activeSelf : true;
        bool isTanganKiriOk = (sarungTanganKiri != null) ? sarungTanganKiri.activeSelf : true;

        apdLengkap =
            isJasOk &&
            isKacamataOk &&
            isMaskerOk &&
            isTanganKananOk &&
            isTanganKiriOk;
    }

    private void TampilkanPeringatanAPD()
    {
        if (warningText == null) return;

        warningText.text = textBelumLengkap;
        warningText.color = warnaBelumLengkap;
    }

    private void TampilkanPanduanSaatIni()
    {
        if (warningText == null) return;

        switch (currentGuideStep)
        {
            case GuideStep.BukaBukuResep:
                warningText.text = stepBukaBukuResep;
                warningText.color = warnaPanduan;
                break;

            case GuideStep.LetakkanBeakerBesar:
                warningText.text = stepLetakkanBeaker;
                warningText.color = warnaPanduan;
                break;

            case GuideStep.AmbilDuaCairan:
                warningText.text = stepAmbilDuaCairan;
                warningText.color = warnaPanduan;
                break;

            case GuideStep.TuangkanCairan:
                warningText.text = stepTuangkanCairan;
                warningText.color = warnaPanduan;
                break;

            case GuideStep.Selesai:
                warningText.text = stepSelesai;
                warningText.color = warnaSelesai;
                break;
        }
    }

    private void ResetPanduanPraktikum()
    {
        currentGuideStep = GuideStep.BukaBukuResep;
        LiquidGrabGuideConnector.ResetJumlahCairanDiambil();
    }

    public void BukaBukuResep()
    {
        if (!BolehLanjutPanduan()) return;

        if (currentGuideStep == GuideStep.BukaBukuResep)
        {
            currentGuideStep = GuideStep.LetakkanBeakerBesar;
            TampilkanPanduanSaatIni();
            Debug.Log("[Panduan Lab] Buku resep sudah dibuka.");
        }
    }

    public void LetakkanBeakerBesarDiBoilingStand()
    {
        if (!BolehLanjutPanduan()) return;

        if (currentGuideStep == GuideStep.LetakkanBeakerBesar)
        {
            currentGuideStep = GuideStep.AmbilDuaCairan;
            TampilkanPanduanSaatIni();
            Debug.Log("[Panduan Lab] Beaker besar sudah diletakkan di boiling stand.");
        }
    }

    public void AmbilDuaCairanDiRak()
    {
        if (!BolehLanjutPanduan()) return;

        if (currentGuideStep == GuideStep.AmbilDuaCairan)
        {
            currentGuideStep = GuideStep.TuangkanCairan;
            TampilkanPanduanSaatIni();
            Debug.Log("[Panduan Lab] Dua cairan sudah diambil.");
        }
    }

    public void TuangkanCairanKeBeakerBesar()
    {
        if (!BolehLanjutPanduan()) return;

        if (currentGuideStep == GuideStep.TuangkanCairan)
        {
            currentGuideStep = GuideStep.Selesai;
            TampilkanPanduanSaatIni();
            Debug.Log("[Panduan Lab] Cairan sudah dituangkan. Praktikum selesai.");
        }
    }

    private bool BolehLanjutPanduan()
    {
        if (!playerDiDalamArea) return false;
        if (!apdLengkap) return false;

        return true;
    }
}