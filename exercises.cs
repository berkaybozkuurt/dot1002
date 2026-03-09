// DRY
// Exercise 1

//What if we need to add 5 more resources (Wood, Iron, etc.)?

public Text goldText;
public Text crystalText;
public Text foodText;

void UpdateResource(Text resourceText, int amount)
{
    resourceText.text = "Amount: " + amount.ToString();
}

// Exercise 2

//What if the audio logic changes (e.g., adding pitch variations)?
void Jump() {
    PlaySound(jumpSound)
 rb.velocity = Vector2.up * jumpForce;
}
void Shoot() {
    PlaySound(shootSound)
 Instantiate(bullet);
}

void PlaySound(AudioClip clip)
{
    AudioSource audio = GetComponent<AudioSource>();
    audio.clip = clip;
    audio.Play();
}

// Exercise 3

//What if we add an invulnerability mechanic later?

void ApplyDamage(int amount) {
 health -= amount;
 if (health < 0) health = 0;
 Debug.Log("Health: " + health);
}

void TakePhysicalDamage(int amount)
{
    ApplyDamage(amount);
}
void TakeMagicDamage(int amount)
{
    ApplyDamage(amount);
}

// Execise 4

//What if the spawn effect changes?
void SpawnGoblin() {
 SpawnMons(goblinPrefab);
}
void SpawnOrc() {
 SpawnMons(orcPrefab);
}

void SpawnMons(GameObject prefab)
{
 Vector3 spawnPos = transform.position + new Vector3(0, 1, 0);
 Instantiate(prefab, spawnPos, Quaternion.identity);
 PlaySpawnParticle(spawnPos);
}

// Exercise 5

//What if the map size increases?
public float mapBoundary = 100f; 

void Move(float direction) {
    transform.Translate(Vector3.right * direction * speed * Time.deltaTime);
    
    Vector3 currentPos = transform.position;
    currentPos.x = Mathf.Clamp(currentPos.x, -mapBoundary, mapBoundary);
    
    transform.position = currentPos;
}

// YAGNI
// Exercise 1

//You are making a simple platformer where a potion just heals 10 HP. What if?
public class HealthPotion {
public int healAmount = 10;
 public void Consume(Player player) {
 player.Heal(healAmount);
 }
}

// Exercise 2

//You are making a simple Pac-Man clone where the player just collects dots for points.
public class CollectibleDot {
 public string itemName = "Dot";
 public int pointValue = 10;
 public void Collect(Player player) {
 player.AddScore(pointValue);
 Debug.Log(itemName + " collected!");
 }
 }

// Exercise 3 

// Code 3 -> You are making a Space Invaders clone where the ship ONLY moves left and right. What if?
public class Spaceship {
    public float moveSpeed = 5f;
 public void MoveHorizontal(float input) {
  transform.Translate(Vector3.right * input * Time.deltaTime);
 }
 }

// Exercise 4 

//You are making a hyper-casual mobile game (1 tap to jump). What if?
public class PlayerStats {
 public float jumpForce = 5f;
}

// Exercise 5 

//The game only has ONE gun that shoots normal bullets. What if?
public interface IWeaponSystem {
 void Fire();
}
public class Pistol : IWeaponSystem
{
    public void Fire()
    {
    
    }
}
// KISS
// Exercise 1

//What if someone reads this boolean check?
public bool IsPlayerDead() {
 return health <= 0;
}

// Exercise 2

//What if we need to initialize a list of starting levels?
List<int> startingLevels = new List<int>{1, 2, 3};
void Start() {
 
}

// Exercise 3

//What if we need to check the enemy type?
void CheckEnemy(string enemyType) {
    switch (enemyType) {
        case "Goblin":
        case "Orc":
        case "Troll":
            Attack(); // Üçü için de sadece bir kere Attack yazdık!
            break;
        default:
            RunAway(); // Geri kalan her şey için
            break;
    }
}

// Exercise 4

//What if we need a simple 5-second cooldown timer?
float cooldownTimer = 5f;

void Update() {
     if (cooldownTimer > 0) {
        cooldownTimer -= Time.deltaTime; 
    }
}
// Exercise 5

//What if we need to find the highest score between two players?
int GetHighestScore(int score1, int score2) {
    // Math kütüphanesinin Max fonksiyonu iki sayıyı alır ve büyük olanı anında geri döndürür.
    return Math.Max(score1, score2); 
}
