
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5.0f; //serializedfield dediğim zaman hem private kalıyor, hem de unity editöründe gözüküyor. public olursa hem private kalmaz hem de unity editöründe gözükür.
    float speedMultiplier = 2.0f; //hız çarpanı
    [SerializeField] float fireCooldown = 0.15f;
    [SerializeField] int BonusDisableWaitTime = 5;
    bool isTripleShot = false; //triple shot powerup'ı alıp almadığımızı tutacak değişken.
    bool isShieldActive = false;
    [SerializeField] GameObject shieldVisual; //kalkanın görselleştirileceği gameobject
    [SerializeField] GameObject tripleShotPrefab;
    float nextFireTime = 0f; //ateş edebileceğim bir sonraki zamanı hesaplamak için, ateş ettiğimde şu anki zamanı alıyor ki bir sonraki zamanı hesaplayabilelim.
    Vector2 moveInput;
    Vector2 xBounds = new Vector2(-9.23f, 9.23f); //x ekseninde sınırları belirliyoruz.
    Vector2 yBounds = new Vector2(-3.8f, 0f); //y ekseninde sınırları belirliyoruz. //neden f? float tipinde bir değer olduğunu belirtmek için f ekliyoruz. yoksa double tipinde olur ve hata verir.
    [SerializeField] int currentLives = 3; //oyuncunun can sayısı
    [SerializeField] GameObject laserPrefab; //ateş ettiğimizde oluşturulacak lazer prefabını tutacak değişken.
    [SerializeField] Transform firePoint; //ateş ettiğimizde lazerin oluşacağı nokta. Bu noktayı unity editöründe belirleyeceğiz.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int score = 0; //oyuncunun skorunu tutacak değişken
    UIManager_sc uim;
    [SerializeField] AudioClip laserSoundClip;
    AudioSource audioSource;
    [SerializeField] GameObject rightEngine, leftEngine;
    
    void Start()
    {
        // this.transform.Translate(Vector3.right); //oyun başında karakteri hareket ettirir.
        // ya da this.transform.Translate(new Vector3(1, 0, 0));
        // this.transform.Translate(Vector3.right * -1); //sola hareket ettirir
        uim = GameObject.Find("Canvas").GetComponent<UIManager_sc>();
        if (uim == null) Debug.LogError("PlayerController::Start uim is NULL"); 
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) Debug.LogError("PlayerController::Start audioSource is NULL");
        else audioSource.clip = laserSoundClip;
    }

    // Update is called once per frame
    void Update()
    {
        // this.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime); // oyun başladğı gibi hızlıca nesne ortadan kaybolur. bunun olmaması için time.deltaTime ile çarpıyoruz. Time.deltaTime, bir önceki frame ile bu frame arasındaki süreyi verir. Bu sayede nesne her frame'de aynı hızda hareket eder.
        // Vector3 direction = new Vector3(moveInput.x, moveInput.y, 0f); //nesneyi x ve y ekseninde hareket ettirmek için direction vektörünü oluşturuyoruz. moveInput.x ve moveInput.y ile input değerlerini alıyoruz.
        this.transform.Translate(moveInput * moveSpeed * Time.deltaTime); //nesneyi x ve y ekseninde hareket ettiriyoruz. moveInput.x ve moveInput.y ile input değerlerini alıyoruz. moveSpeed ile hızını ayarlıyoruz. Time.deltaTime ile frame rate bağımsız hale getiriyoruz.
        ClampPosition(); //ClampPosition() fonksiyonunu çağırıyoruz. Bu fonksiyon nesnenin ekran alanının dışına çıkmamasını sağlıyor.
    }
    public void OnMove(InputValue value) //oyuncunun hareket inputunu alır. Unity arkaplanında bir input girildiğinde bu fonksiyon otomatik olarak çağırılır.
    {
        moveInput = value.Get<Vector2>(); //input değerleri x ve y ekseninde olduğu için Vector2 tipinde alıyoruz. moveInput değişkenine atıyoruz.
        Debug.Log(moveInput); // Debug.Log(moveInput) ile input değerini konsola yazdırıyoruz.
    }

    //oyuncumun ekran alanının dışına çıkmamasını istiyorum. ne yapmam gerek?
    void ClampPosition()
    {
        Vector3 p = transform.position; //nesnenin pozisyonunu alıyo.
        p.x = Mathf.Clamp(p.x, xBounds.x, xBounds.y); //nesnenin x pozisyonunu sınırlıyoruz.
        p.y = Mathf.Clamp(p.y, yBounds.x, yBounds.y); //nesnenin y pozisyonunu sınırlıyoruz.
        transform.position = p;
    }

    //Ateş etmemizi sağlayacak fonksiyon. Oyuncunun ateş etme inputunu alır. Unity arkaplanında bir input girildiğinde bu fonksiyon otomatik olarak çağırılır.
    public void OnFire(InputValue value)
    {
        //Debug.Log("Fire!"); // Konsola yazdırıyoruz.
        // Vector3 pos = new Vector3(this.transform.position.x, this.transform.position.y + 1.0f, this.transform.position.z); // Oyuncunun pozisyonuna göre lazerin oyuncunun üstünde oluşmasını sağlıyoruz.
        tryFire();
    }

    void tryFire()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown; //nextFireTime'ı güncelliyoruz. fireCooldown ile bir sonraki ateş etme zamanını belirliyoruz.
        
        if (isTripleShot)
        {
            Instantiate(tripleShotPrefab, firePoint.position, firePoint.rotation);
        }
        else
        {
            Instantiate(laserPrefab, firePoint.position, firePoint.rotation); //Instantiate ile lazer prefabını oluşturuyoruz. pos ile lazerin pozisyonunu alıyoruz. Quaternion.identity ile rotasyonunu sıfırlıyoruz.
        }
        audioSource.Play();
    }

    public void TakeDamage()
    {
        if(currentLives <= 0) return; //oyuncu zaten öldüyse veya kalkan etkinsealt satırları çalıştırmaz.
        if (!isShieldActive) //kalkan etkin değilse
        {
            currentLives--;
            if(currentLives == 2) rightEngine.SetActive(true);
            else if(currentLives == 1) leftEngine.SetActive(true);
            
            Debug.Log("Player took damage! Current lives: " + currentLives);
            uim.updateLives(currentLives); //can barını güncelleme
        }
        else 
        {
            isShieldActive = false; //kalkan akstifse ve hasar aldıysa kalkanı öldür
            shieldVisual.SetActive(false); //kalkan görseli gitcek
        }

        if (currentLives <= 0)
        {
            SpawnManager_sc sm;
            sm = GameObject.Find("SpawnManager").GetComponent<SpawnManager_sc>();

            if(sm==null) Debug.LogError("PlayerController::TakeDamage sm is NULL");
            else sm.OnPlayerDeath();

            Destroy(gameObject); //canı 0 olduğunda yok olur.
            //Destroy'dan sonra o obje yok olacağından script de yok olur, o yüzden bundan sonra kod yazmamın anlamı yok. Çalışmayacaktır.
        }
    }

    public void enableTripleShot()
    {
        isTripleShot = true;
        //bu durum geçici olmalı ve x saniye sonra iptal edilmeli.
        StartCoroutine(DisableBonusRoutine());
    }

    public void enableSpeedBoost()
    {
        moveSpeed *= speedMultiplier; //2 ile çarptı
        StartCoroutine(DisableBonusRoutine());
    }

    public void enableShield()
    {
        //shield etkinleştir
        isShieldActive = true;
        Debug.Log("Shield enabled!");
        shieldVisual.SetActive(true); //kalkan görselleştiriliyor
        StartCoroutine(DisableBonusRoutine());
    }

    IEnumerator DisableBonusRoutine()
    {
        yield return new WaitForSeconds(BonusDisableWaitTime);
        if(isTripleShot) isTripleShot = false;
        else if(moveSpeed > 10f) moveSpeed /= speedMultiplier; //yine speedMultiplier'a bölerek eski hıza geliyoruz
        else if(isShieldActive) {
            isShieldActive = false;
            shieldVisual.SetActive(false);
        }
    }

    public void AddScore(int score)
    {
        this.score += score;
        if (uim != null)
            uim.updateScoreTMP(this.score);
    }
}
