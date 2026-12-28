> **MANDATORY:** All C# code written or modified, and every scene and prefab created or edited, in this Unity project MUST follow every rule in this file.
> When a rule says "Update", it applies to `Update`, `FixedUpdate`, `LateUpdate`, `OnTriggerStay` and `OnCollisionStay`.
> If a rule cannot be followed, explain why in a comment next to the code.
> **Project name:** `Project_Name` in this file is a placeholder. Replace it with the root namespace of the current project: follow the namespace already used in its scripts or, if there is none, derive it from the Unity project folder name in PascalCase (no spaces or hyphens). Never write `Project_Name` literally in code.

## 1. Naming Convention

- All names (classes, methods, variables, folders, GameObjects) MUST be in English. No Vietnamese, no non-ASCII characters.
- Variables must have clear meaning, must not duplicate the name of any method or class, and should be nouns.
- Methods must be short but fully describe what they do, and should start with a verb.
- Do not over-abbreviate: use `alpha` and `CalculateDamage()`, not `a` and `Calc()`.

| Element | Convention | Example |
|---|---|---|
| Namespace | PascalCase | `namespace Project_Name.Gameplay {}` |
| Class / Struct | PascalCase | `public class PlayerController {}` |
| Abstract class | PascalCase, prefix `Abstract` | `public abstract class AbstractEnemy {}` |
| Interface | PascalCase, prefix `I` | `public interface IDamageable {}` |
| Enum (type & values) | PascalCase | `public enum State { Attack, Patrol, Idle }` |
| Method | PascalCase, verb | `DoSomething()` |
| Property | PascalCase | `public int Health { get; private set; }` |
| Event / Action / UnityEvent | PascalCase | `public event Action AttackAction;` `public UnityEvent OnDoneEvent;` |
| Field (private, protected, public) | camelCase | `private int myInt = 0;` |
| Static field | PascalCase | `public static int MyStaticInt = 1;` |
| Parameter / local variable | camelCase | `void Move(float moveSpeed)` |
| Constant | UPPERCASE with `_` | `public const int MAX_LEVEL = 99;` |
| Readonly field (incl. static readonly) | UPPERCASE with `_` | `public readonly string MY_READONLY_VALUE = "Readonly";` |
| Folder (Assets) | PascalCase, English | `Assets/Scripts/Gameplay` |
| GameObject (Scene/Prefab) | PascalCase, English | `PlayerSpawnPoint` |

## 2. Best Practices with C#

- Put every class inside a namespace.
- Always include access level modifiers, including on Unity callbacks (`private void Start()`).
- Expose public data only through properties (getter/setter). Fields that must show in the Inspector use `[SerializeField] private`.
- Never hard-code strings used for logic. Put them in constants, or in an `enum` when reused many times (e.g. Animator parameters, tags, scene names).
- Put special or global constants (e.g. `FRAME_RATE`, `MAX_LEVEL_CHARACTER`, tags such as `PLAYER_TAG`) in one `public static class Constant` in `Constant.cs`, namespace `Project_Name`.
- Put gameplay stats and tuning values (e.g. health, damage, speed, cooldown, spawn rate) as `const` fields in one separate `public static class GameStat` in `GameStat.cs`, namespace `Project_Name`, so they are easy to find, reuse and change in one place. Keep it separate from `Constant`. Prefix each stat with the object it belongs to.
  ```csharp
  namespace Project_Name
  {
      public static class GameStat
      {
          public const int PLAYER_MAX_HEALTH = 100;
          public const float PLAYER_MOVE_SPEED = 5f;
          public const float ENEMY_ATTACK_COOLDOWN = 1.5f;
      }
  }
  ```
- Use constants directly through their class name: `GameStat.PLAYER_MOVE_SPEED`, `Constant.PLAYER_TAG`. `Constant`, `GameStat` and any other class that only holds constants MUST be `public static class`. Never create an instance of them, and never store them in a field or pass them as a parameter.
  ```csharp
  //Bad
  private GameStat gameStat = new GameStat();
  float speed = gameStat.PLAYER_MOVE_SPEED;

  //Good
  transform.Translate(direction * GameStat.PLAYER_MOVE_SPEED * Time.deltaTime);
  ```
- Never re-declare an existing constant under another name. Do not create a `const`, `readonly` or `static readonly` field, or a property, whose value is only another constant. Use the original constant directly everywhere it is needed, so each value has exactly one name in one place.
  ```csharp
  //Bad: aliases of existing constants
  private const float MOVE_SPEED = GameStat.PLAYER_MOVE_SPEED;
  private static readonly string PLAYER_TAG = Constant.PLAYER_TAG;
  private float MoveSpeed => GameStat.PLAYER_MOVE_SPEED;

  //Good: use the original constant
  if (other.CompareTag(Constant.PLAYER_TAG))
  {
      transform.Translate(direction * GameStat.PLAYER_MOVE_SPEED * Time.deltaTime);
  }
  ```
  Not aliases, and allowed:
  - A field that starts at a constant value and changes at runtime: `private int currentHealth = GameStat.PLAYER_MAX_HEALTH;`
  - A new constant inside `Constant` / `GameStat` that computes a different value from other constants: `public const int BOSS_MAX_HEALTH = ENEMY_MAX_HEALTH * BOSS_HEALTH_MULTIPLIER;`
- No magic numbers. Put special or frequently used numbers in named variables or constants (stats go in `GameStat`, see above).
- Each class and each method should do exactly one job (Single Responsibility).
- Every `if`, `else if` and `else` MUST use braces `{}`, with the body on a new line. This also applies to guard clauses and single-statement bodies.
  ```csharp
  //Bad
  if (isDead) return;
  if (isDead) { return; }

  //Good
  if (isDead)
  {
      return;
  }
  ```
- Limit the use of `foreach`. Prefer a `for` loop. Use `foreach` only when the collection has no index access (e.g. `Dictionary`, `HashSet`).
- Do not nest more than 3 levels of conditions or loops. Use early return or guard clauses, or extract a method.
- Avoid duplicate code. Extract shared logic into methods or base classes.
- When several classes do the same job and differ only in a few parts, create one common base class (usually `abstract`, prefix `Abstract`) that holds the shared logic, and make each class inherit from it. Put the parts that differ in `abstract` / `virtual` methods that each child class overrides.
  ```csharp
  public abstract class AbstractEnemy : MonoBehaviour
  {
      public void TakeDamage(int damage) { /* shared logic */ }

      protected abstract void Attack();
  }

  public class MeleeEnemy : AbstractEnemy
  {
      protected override void Attack() { /* melee only */ }
  }

  public class RangedEnemy : AbstractEnemy
  {
      protected override void Attack() { /* ranged only */ }
  }
  ```
- Never compare `float` with `==`. Use `Mathf.Approximately` or a tolerance.
- Never call `List.Remove` while iterating forward. Iterate backwards with `RemoveAt`, or use `RemoveAll`.
- Prefer ternary for simple assignments: `result = x1 > x2 ? b : c;`
- Keep code clean and consistently formatted (`Ctrl + K + F` in Visual Studio).

## 3. Comment Rules

- Do not overuse comments. Let method and variable names describe the code.
- Complicated methods MUST have an XML doc comment explaining the method and defining its parameters (`summary`, `param`, `returns`).
- Use only these comment markers: `//TODO:` (still needs to be done), `//FIXME:` (must be fixed urgently), `//UNDONE:` (not finished), `//TEST:` (test-only, change or remove when done).

## 4. Best Practices with C# in Unity

### 4.1 Forbidden

- DO NOT use `Invoke("MethodName")`, `InvokeRepeating`, `SendMessage` or `BroadcastMessage`. Use direct calls, events or coroutines.
- DO NOT use hierarchy-searching APIs anywhere at runtime (not only in Update), because they break silently when the hierarchy changes. Use `[SerializeField]` references instead:
  - `GetComponentInChildren` / `GetComponentsInChildren`
  - `GetComponentInParent` / `GetComponentsInParent`
  - `transform.GetChild(i)`, `transform.childCount` loops, `foreach (Transform child in transform)`
  - `transform.parent` / `transform.Find`
  - `GameObject.Find` / `FindObjectOfType` / `FindObjectsOfType` / `FindWithTag`
- DO NOT call these inside Update or any loop: `GetComponent` / `GetComponents`, `Instantiate` / `Destroy` (use object pooling), `Resources.Load`.
- Avoid negative scale to flip objects. Use rotation or `SpriteRenderer.flipX/flipY`.
- Do not hook public methods through Inspector UnityEvents when it can be done in code.

### 4.2 References & Component Access

- Prefer `[SerializeField] private` references assigned in the Inspector over `GetComponent`, for components on the same object, children and other objects.
- If a child list is needed, serialize it as an array/list (`[SerializeField] private Transform[] spawnPoints;`) instead of iterating `transform`.
- `GetComponent` on the object itself is allowed only once, in `Awake`, and the result MUST be cached in a field.
- To auto-fill serialized references in the Editor, use `Reset()` or `OnValidate()`. These are the only places where `GetComponent` / `GetComponentInChildren` are allowed.
- Always null-check or `Debug.Assert` required serialized references in `Awake`, inside `#if UNITY_EDITOR`:
  ```csharp
  private void Awake()
  {
  #if UNITY_EDITOR
      Debug.Assert(rigidbodyComponent != null, $"{name}: rigidbodyComponent is not assigned.");
  #endif
  }
  ```

### 4.3 Physics Callbacks (OnTriggerEnter, OnCollisionEnter, …)

- Filter by `CompareTag` or layer before any component lookup.
- Use `TryGetComponent` instead of `GetComponent` + null check.
- `OnTriggerStay` / `OnCollisionStay` run every physics frame: treat them like Update. Cache looked-up components in a `Dictionary` keyed by `Collider`, and remove the entry in `OnTriggerExit` / `OnCollisionExit`.
- For high-frequency `OnTriggerEnter` / `OnCollisionEnter` (bullets, many enemies), apply the same cache, or use a central registry (e.g. a manager that maps `Collider` → component when objects spawn).
- The same rules apply to the 2D versions (`OnTriggerEnter2D`, `OnCollisionEnter2D`, `Collider2D`, …).
  ```csharp
  private readonly Dictionary<Collider, Enemy> ENEMY_CACHE = new Dictionary<Collider, Enemy>();

  private void OnTriggerStay(Collider other)
  {
      if (!other.CompareTag(Constant.ENEMY_TAG))
      {
          return;
      }

      if (!ENEMY_CACHE.TryGetValue(other, out Enemy enemy))
      {
          if (!other.TryGetComponent(out enemy))
          {
              return;
          }

          ENEMY_CACHE[other] = enemy;
      }

      enemy.TakeDamage(damagePerTick * Time.fixedDeltaTime);
  }

  private void OnTriggerExit(Collider other)
  {
      ENEMY_CACHE.Remove(other);
  }
  ```

### 4.4 Required

- Always compare tags with `CompareTag`. Never use `tag ==`.
- Wrap every `Debug.Log` / `Debug.LogWarning` / `print` in `#if UNITY_EDITOR`, or remove it if no longer needed.
- Remove all empty Unity callbacks (`Awake`, `Start`, `Update`, `FixedUpdate`, `LateUpdate`, `OnTriggerEnter`, …).
- Use `Time.deltaTime` (or `Time.fixedDeltaTime` in `FixedUpdate`) for all time-based movement and timers.
- Mark non-moving scene objects as Static (`isStatic`) to enable batching and baking.

### 4.5 Class layout for MonoBehaviour

Members in a class inheriting from `MonoBehaviour` must be ordered as follows:
1. Constants / static fields
2. Serialized and private fields
3. Properties and events
4. Unity callbacks, in lifecycle order: `Reset`/`OnValidate` → `Awake` → `OnEnable` → `Start` → `FixedUpdate` → `Update` → `LateUpdate` → `OnTrigger*/OnCollision*` → `OnDisable` → `OnDestroy`
5. Public methods
6. Private methods

### 4.6 Size limits

Classes should be less than 1000 lines. Methods should be less than 100 lines.

### 4.7 Architecture

- Manager classes may use singletons and static methods, but must not rely on a specific scene or a specific object order to work.
- Limit `static` members, including `private static` fields and methods. Do not make a method `static` just so another class can call it. First check whether the class that owns the method can already be reached from the caller (a `[SerializeField]` reference, a singleton instance, an event, …) and call it through that. `const` fields in `Constant` and `GameStat` are not affected by this rule.
- Use `UnityAction` / `UnityEvent` or C# `event Action` for events between systems instead of direct references where possible.
- Use `[System.Serializable]` on plain data classes/structs that need to be edited in the Inspector.
- Put every `[System.Serializable]` class or struct in its own `.cs` file with the same name (e.g. `WaveData` in `WaveData.cs`), inside the project namespace. Never nest it inside a `MonoBehaviour` or another class, and never declare it in the same file as another type. Server-generated files (see below) are excluded.
  ```csharp
  //Bad: data class nested inside EnemySpawner.cs
  public class EnemySpawner : MonoBehaviour
  {
      [System.Serializable]
      public class WaveData { /* ... */ }
  }

  //Good: WaveData.cs
  using UnityEngine;

  namespace Project_Name.Gameplay
  {
      [System.Serializable]
      public class WaveData
      {
          [SerializeField] private int enemyCount;
          [SerializeField] private float spawnInterval;

          public int EnemyCount => enemyCount;
          public float SpawnInterval => spawnInterval;
      }
  }
  ```
- In projects with an API: if the server already generates enums or classes (models, DTOs), use them directly in gameplay code. Do not create a local copy of the class just to pass the data through. A local copy has to be updated by hand every time the server adds or removes a field, which causes extra work and bugs. Do not edit the generated files either, because they are overwritten on the next generation.
  ```csharp
  //Bad: local copy of the server data
  public class LocalPlayerData
  {
      public int Level;
      public int Gold;
  }

  LocalPlayerData playerData = new LocalPlayerData { Level = response.Level, Gold = response.Gold };

  //Good: use the generated class directly
  PlayerResponse playerData = response;
  ```

### 4.8 Preferred Unity APIs

| Purpose | Use |
|---|---|
| Move linearly to a target | `Vector3.MoveTowards` |
| Move in a direction | `Transform.Translate` |
| Physics-based movement | `Rigidbody.velocity` |
| Find colliders in range | `Physics.OverlapSphere` (prefer `OverlapSphereNonAlloc` in Update) |
| Detect hit along a ray | `Physics.Raycast` |
| Get a component from a collider | `TryGetComponent` |
| Interpolate between values (0–1) | `Mathf.Lerp`, `Vector3.Lerp` |
| Clamp a value in a range | `Mathf.Clamp` |
| Rotation from Euler angles | `Quaternion.Euler` |
| Local direction of an object | `transform.up`, `transform.right`, `transform.forward` |
| Local transform values | `transform.localPosition`, `localRotation`, `localScale` |

### 4.9 List Items

When a feature displays a list of objects (inventory, shop, leaderboard, catch results, …), split it into two classes:

- **Item class** (e.g. `FishCatchRow`): one class in its own `.cs` file, attached to the root of the item prefab (see 5.3). It owns everything about ONE item: holding its data, displaying that data on its UI, calculating its own values (reward, price, score, …) and handling its own buttons.
- **List/manager class** (e.g. `FishManager`): only gets the data, gets item instances from a pool or a serialized array (NEVER `Instantiate` inside the loop, see 4.1), passes each data entry to an item through one public method such as `Setup(data)`, and reacts to item events.
- NEVER write per-item display or calculation methods (`ShowRow`, `CalculateRowReward`, …) in the manager class, and NEVER let the manager edit an item's child UI directly.
- An item reports user actions through an event (`public event Action<FishCatchRow> SelectAction;`) and MUST NOT hold a reference to its manager.
- When the manager needs a total (e.g. total reward), it sums the values the items expose (`row.Reward`) instead of recalculating them.

```csharp
//Bad: FishManager.cs handles the logic of every row
public class FishManager : MonoBehaviour
{
    [SerializeField] private TMP_Text[] rowRewardTexts;

    private void ShowRow(int index, FishCatchData data) { /* ... */ }
    private int CalculateRowReward(FishCatchData data) { /* ... */ }
}

//Good: FishCatchRow.cs — one row owns its own display and logic
public class FishCatchRow : MonoBehaviour
{
    [SerializeField] private TMP_Text fishNameText;
    [SerializeField] private TMP_Text rewardText;

    private FishCatchData catchData;

    public int Reward { get; private set; }

    public void Setup(FishCatchData data)
    {
        catchData = data;
        Reward = CalculateReward();
        ShowData();
    }

    private int CalculateReward()
    {
        return Mathf.RoundToInt(catchData.Weight * GameStat.FISH_REWARD_PER_KG);
    }

    private void ShowData()
    {
        fishNameText.text = catchData.FishName;
        rewardText.text = Reward.ToString();
    }
}

//Good: FishManager.cs — only fills the list and coordinates the rows
public class FishManager : MonoBehaviour
{
    [SerializeField] private FishCatchRow[] catchRows;

    public int TotalReward { get; private set; }

    public void ShowCatchList(List<FishCatchData> catches)
    {
        TotalReward = 0;

        for (int i = 0; i < catchRows.Length; i++)
        {
            bool hasData = i < catches.Count;
            catchRows[i].gameObject.SetActive(hasData);

            if (hasData)
            {
                catchRows[i].Setup(catches[i]);
                TotalReward += catchRows[i].Reward;
            }
        }
    }
}
```

## 5. Unity Editor & Project Structure

- Folder names and GameObject names must be English and PascalCase.
- Lock the Inspector when dragging references for multiple objects, to avoid assigning to the wrong object.

### 5.1 Scene Hierarchy

- Group related objects under one empty parent GameObject by role and rendering type. NEVER leave gameplay, UI, 3D or 2D objects loose at the scene root.
- Use these root groups (create only the ones the scene needs, in this order):

  | Root group | Contains |
  |---|---|
  | `Managers` | Singletons and systems with no visuals (`GameManager`, `AudioManager`, `PoolManager`, …) |
  | `Cameras` | All cameras and camera rigs |
  | `Lighting` | Directional light, light probes, reflection probes, global volumes |
  | `World3D` | Everything rendered with `MeshRenderer` / `SkinnedMeshRenderer` (level, props, characters) |
  | `World2D` | Everything rendered with `SpriteRenderer` / `Tilemap` |
  | `UI` | All screen-space Canvases and the `EventSystem` (see 5.2) |
  | `Runtime` | Empty containers that receive objects spawned or pooled at runtime (`Bullets`, `Enemies`, `Effects`) |

- Inside a root group, sub-group again by purpose (`World3D/Environment`, `World3D/Characters`, `World3D/Props`). Keep the hierarchy at most 4 levels deep below a root group: deep hierarchies make every moving parent more expensive.
- Group parents MUST have a reset Transform: position `(0, 0, 0)`, rotation `(0, 0, 0)`, scale `(1, 1, 1)`, and no components other than `Transform`, so they never offset their children.
- NEVER mix 3D and 2D objects in the same group. Each rendering type has its own sorting rules (sorting layers / order in layer for 2D, depth for 3D) and must stay easy to find.
- Objects spawned at runtime MUST be parented to a container under `Runtime`, passed through a `[SerializeField] private Transform` reference: `Instantiate(bulletPrefab, bulletContainer)`. Never leave spawned objects at the scene root.
- Mark every group whose content never moves (e.g. `World3D/Environment`) and all its children as Static (see 4.4).

  ```text
  //Good
  GameplayScene
  ├── Managers
  │   ├── GameManager
  │   └── PoolManager
  ├── Cameras
  │   └── MainCamera
  ├── Lighting
  │   └── DirectionalLight
  ├── World3D
  │   ├── Environment        (Static)
  │   ├── Characters
  │   └── Props
  ├── World2D
  │   └── Background
  ├── UI
  │   ├── EventSystem
  │   ├── HudCanvas
  │   └── PopupCanvas
  └── Runtime
      ├── Bullets
      └── Effects
  ```

### 5.2 UI Canvas & Safe Area

- Put every screen-space Canvas (`Screen Space - Overlay` / `Screen Space - Camera`) under the single `UI` root group. The scene MUST have exactly one `EventSystem`, placed under `UI`.
- Split UI into separate Canvases by screen and by update frequency (`HudCanvas` for often-changing values, `MenuCanvas`, `PopupCanvas`, …). A change to one element rebuilds its whole Canvas, so frequently updated UI MUST NOT share a Canvas with static UI.
- Exception: a World Space Canvas that belongs to one object (e.g. an enemy health bar) stays inside that object's prefab, not under `UI`.
- Every Canvas MUST have a `CanvasScaler` set to `Scale With Screen Size`, with the reference resolution of the UI design.
- Every screen-space Canvas built for mobile MUST have a `SafeArea` child: a full-stretch `RectTransform` with the `SafeArea` component below. All buttons, text and interactive elements go inside `SafeArea`, so notches, rounded corners and the home indicator never cover them. Only full-screen backgrounds go outside it, as the first sibling.

  ```text
  HudCanvas                (Canvas, CanvasScaler, GraphicRaycaster)
  ├── Background           (full-screen image, outside the safe area)
  └── SafeArea             (full-stretch RectTransform + SafeArea)
      ├── TopBar
      └── BottomBar
  ```

  ```csharp
  using UnityEngine;

  namespace Project_Name.UI
  {
      [RequireComponent(typeof(RectTransform))]
      public class SafeArea : MonoBehaviour
      {
          [SerializeField] private RectTransform safeAreaRect;

          private int lastScreenWidth;
          private int lastScreenHeight;
          private ScreenOrientation lastOrientation;

          private void Reset()
          {
              safeAreaRect = GetComponent<RectTransform>();
          }

          private void Awake()
          {
  #if UNITY_EDITOR
              Debug.Assert(safeAreaRect != null, $"{name}: safeAreaRect is not assigned.");
  #endif
              ApplySafeArea();
          }

          private void Update()
          {
              if (HasScreenChanged())
              {
                  ApplySafeArea();
              }
          }

          private bool HasScreenChanged()
          {
              return Screen.width != lastScreenWidth
                  || Screen.height != lastScreenHeight
                  || Screen.orientation != lastOrientation;
          }

          private void ApplySafeArea()
          {
              lastScreenWidth = Screen.width;
              lastScreenHeight = Screen.height;
              lastOrientation = Screen.orientation;

              Rect safeArea = Screen.safeArea;
              Vector2 anchorMin = safeArea.position;
              Vector2 anchorMax = safeArea.position + safeArea.size;

              anchorMin.x /= Screen.width;
              anchorMin.y /= Screen.height;
              anchorMax.x /= Screen.width;
              anchorMax.y /= Screen.height;

              safeAreaRect.anchorMin = anchorMin;
              safeAreaRect.anchorMax = anchorMax;
          }
      }
  }
  ```

- Check every UI screen in the Device Simulator (`Window > General > Device Simulator`) on at least one device with a notch, in every orientation the game supports, before considering it done.

### 5.3 Prefabs

- Any GameObject that has a script whose `[SerializeField]` references point to its own components or children MUST be saved as a prefab. The prefab keeps those internal references together, so the object can be edited in Prefab Mode and reused without re-assigning anything.
  ```text
  //Good: Player.prefab — every reference of PlayerController is inside the prefab
  Player                   (PlayerController → animator, weaponSocket, healthBar)
  ├── Model                (Animator)
  ├── WeaponSocket
  └── HealthBarCanvas      (World Space Canvas)
  ```
- Edit prefab content in Prefab Mode, not on a scene instance. Apply or revert instance overrides on purpose; NEVER leave unexplained overrides on a scene instance.
- NEVER unpack a prefab instance in a scene to edit it. Change the prefab, or create a variant.
- A prefab asset cannot store references to scene objects. Assign references to objects outside the prefab on the scene instance, or pass them at runtime through a public method or event when the prefab is spawned (e.g. `enemy.Initialize(target)`).
- Use Nested Prefabs for reusable parts (e.g. a `Weapon` prefab inside `Player`). Use Prefab Variants when several prefabs differ only in a few values or components, the same idea as the `Abstract` base class rule in section 2.
- Save prefabs in `Assets/Prefabs/<Category>` (`Assets/Prefabs/Characters`, `Assets/Prefabs/UI`). The prefab file name MUST match its root GameObject name, in PascalCase.