using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GemDoorPuzzle : MonoBehaviour
{
    [Header("Emerald Area")]
    public Collider emeraldZone;
    [Tooltip("Optional: where the emerald snaps to once placed.")]
    public Transform emeraldSocket;
    public string emeraldTag = "Emerald";

    [Header("Ruby Area")]
    public Collider rubyZone;
    [Tooltip("Optional: where the ruby snaps to once placed.")]
    public Transform rubySocket;
    public string rubyTag = "Ruby";

    [Header("Door")]
    public Transform door;
    [Tooltip("How far the door slides, in its parent's local space.")]
    public Vector3 openOffset = new Vector3(0f, 4f, 0f);
    [Tooltip("Optional rotation for a hinged door (euler angles). Leave at 0 for a sliding door.")]
    public Vector3 openRotation = Vector3.zero;
    public float openDuration = 2f;

    [Header("Audio (optional)")]
    public AudioClip placeSound;
    public AudioClip doorSound;

    [Header("Events (optional)")]
    public UnityEvent onGemPlaced;
    public UnityEvent onDoorOpened;

    [Header("Debug")]
    public bool debugLogs = true;

    public bool EmeraldPlaced { get; private set; }
    public bool RubyPlaced { get; private set; }
    public bool DoorOpen { get; private set; }

    private float checkTimer;

    private void Start()
    {
        if (emeraldZone == null) Debug.LogWarning("GemDoorPuzzle: Emerald Zone is not assigned.", this);
        if (rubyZone == null) Debug.LogWarning("GemDoorPuzzle: Ruby Zone is not assigned.", this);
        if (door == null) Debug.LogWarning("GemDoorPuzzle: Door is not assigned.", this);
    }

    private void Update()
    {
        if (DoorOpen) return;

        // Checking a few times a second is plenty
        checkTimer -= Time.deltaTime;
        if (checkTimer > 0f) return;
        checkTimer = 0.2f;

        if (!EmeraldPlaced) EmeraldPlaced = TryPlaceGem(emeraldZone, emeraldTag, emeraldSocket);
        if (!RubyPlaced) RubyPlaced = TryPlaceGem(rubyZone, rubyTag, rubySocket);

        if (EmeraldPlaced && RubyPlaced)
            StartCoroutine(OpenDoor());
    }

    private bool TryPlaceGem(Collider zone, string gemTag, Transform socket)
    {
        if (zone == null) return false;

        // Uses the zone's bounds, so keep the zones unrotated.
        // Collide (not Ignore) so gems with trigger colliders are still found.
        Bounds b = zone.bounds;
        Collider[] hits = Physics.OverlapBox(b.center, b.extents, Quaternion.identity, ~0, QueryTriggerInteraction.Collide);

        foreach (Collider hit in hits)
        {
            Item item = hit.GetComponentInParent<Item>();
            if (item == null) continue;                        // only dropped items count, not the player or walls

            if (debugLogs)
                Debug.Log($"GemDoorPuzzle: '{item.name}' is inside '{zone.name}' (object tag '{item.tag}', collider tag '{hit.tag}', wanted '{gemTag}')", item);

            if (!hit.CompareTag(gemTag) && !item.CompareTag(gemTag)) continue;

            PlaceGem(item, socket);
            return true;
        }
        return false;
    }

    private void PlaceGem(Item item, Transform socket)
    {
        GameObject gem = item.gameObject;

        // Stop it moving, then lock it in place
        Rigidbody rb = gem.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (socket != null)
            gem.transform.SetPositionAndRotation(socket.position, socket.rotation);

        // Removing the Item component means it can't be highlighted or picked up again
        Destroy(item);

        if (debugLogs) Debug.Log($"GemDoorPuzzle: placed '{gem.name}'. Emerald: {EmeraldPlaced}, Ruby: {RubyPlaced}", gem);

        if (placeSound != null) AudioSource.PlayClipAtPoint(placeSound, gem.transform.position);
        onGemPlaced?.Invoke();
    }

    private IEnumerator OpenDoor()
    {
        DoorOpen = true;
        if (debugLogs) Debug.Log("GemDoorPuzzle: both gems placed, opening door.", this);

        if (doorSound != null && door != null)
            AudioSource.PlayClipAtPoint(doorSound, door.position);

        if (door != null)
        {
            Vector3 startPos = door.localPosition;
            Quaternion startRot = door.localRotation;
            Vector3 endPos = startPos + openOffset;
            Quaternion endRot = startRot * Quaternion.Euler(openRotation);
            float duration = Mathf.Max(openDuration, 0.01f);

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                door.localPosition = Vector3.Lerp(startPos, endPos, k);
                door.localRotation = Quaternion.Slerp(startRot, endRot, k);
                yield return null;
            }

            door.localPosition = endPos;
            door.localRotation = endRot;
        }

        onDoorOpened?.Invoke();
    }
}