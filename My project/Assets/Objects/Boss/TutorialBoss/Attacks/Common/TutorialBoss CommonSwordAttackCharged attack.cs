using UnityEngine;

public class TutorialBossCommonSwordAttackChargedattack : TutorialBossAttackAttack
{

    public Material trailMaterial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Vector3 blade_scale;

    private SwordTrail swordTrail;

    protected override void Start()
    {
        base.Start();
        blade_scale = blade.transform.localScale;

        swordTrail = sword.transform.Find("trail").GetComponent<SwordTrail>();
        swordTrail.ActivateAll();
    }

    Vector3 lastPos;
    Quaternion lastRot;

    protected override void Update()
    {
        base.Update();
        animator.Update(0);
        Vector3 curPos = blade.transform.position;
        Quaternion curRot = blade.transform.rotation;
        if (lastPos != null)
        {
            Vector3 dir = curPos - lastPos;
            knockbackDir = dir;
            Quaternion midRot = Quaternion.Slerp(lastRot, curRot, 0.5f);
            RaycastHit[] hits = Physics.BoxCastAll(lastPos, blade_scale / 2, dir, midRot, dir.magnitude);
            if (dir.sqrMagnitude > 0f)
            {
                DrawBoxCast(lastPos, curPos, blade_scale / 2, midRot);
            }
            System.Array.Sort(hits, (hit1, hit2) => hit1.distance.CompareTo(hit2.distance));
            foreach (RaycastHit hit in hits)
            {
                OnRaycastHit(hit.collider);
            }
        }
        lastPos = curPos;
        lastRot = curRot;
    }

    private void DrawBoxCast(Vector3 start, Vector3 end, Vector3 halfExtents, Quaternion rotation)
    {
        Vector3[] startCorners = GetBoxCorners(start, halfExtents, rotation);
        Vector3[] endCorners = GetBoxCorners(end, halfExtents, rotation);
        Color debugColor = Color.red;

        DrawBoxEdges(startCorners, debugColor);
        DrawBoxEdges(endCorners, debugColor);

        for (int i = 0; i < startCorners.Length; i++)
        {
            Debug.DrawLine(startCorners[i], endCorners[i], debugColor, 1f);
        }
    }

    private Vector3[] GetBoxCorners(Vector3 center, Vector3 halfExtents, Quaternion rotation)
    {
        Vector3[] corners = new Vector3[8];
        int index = 0;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 localCorner = new Vector3(
                        halfExtents.x * x,
                        halfExtents.y * y,
                        halfExtents.z * z);
                    corners[index++] = center + rotation * localCorner;
                }
            }
        }

        return corners;
    }

    private void DrawBoxEdges(Vector3[] corners, Color color)
    {
        int[] edgePairs =
        {
            0, 1, 0, 2, 0, 4,
            1, 3, 1, 5,
            2, 3, 2, 6,
            3, 7,
            4, 5, 4, 6,
            5, 7,
            6, 7
        };

        for (int i = 0; i < edgePairs.Length; i += 2)
        {
            Debug.DrawLine(corners[edgePairs[i]], corners[edgePairs[i + 1]], color, 1f);
        }
    }

    virtual protected void OnRaycastHit(Collider other)
    {
        if (other.TryGetComponent<PlayerScript>(out PlayerScript player))
        {
            if (canDamage)
            {
                OnHitCharacter(other.gameObject);
            }
        }
        else if (other.TryGetComponent<PlayerParryBoxscript>(out PlayerParryBoxscript parryBox))
        {
            OnHitParryBox(parryBox);
        }
    }
    protected override void DamageCharacter(GameObject player)
    {
        damage = energy * 5;
        base.DamageCharacter(player);
    }

    void OnDestroy()
    {
        swordTrail.DeactivateAll();
    }
}
