using UnityEngine;

public class TutorialBossCommonSwordAttackattack : TutorialBossAttackAttack
{
    Vector3 blade_scale;

    protected override void Start()
    {
        base.Start();
        blade_scale = blade.transform.localScale;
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
            //  copilot code
            if (dir.sqrMagnitude > 0f)
            {
                DrawBoxCast(lastPos, curPos, blade_scale / 2, midRot);
                // Debug.Log("hi");
            }
            //  copilot code end
            System.Array.Sort(hits, (hit1, hit2) => hit1.distance.CompareTo(hit2.distance));
            foreach (RaycastHit hit in hits)
            {
                OnRaycastHit(hit.collider);
            }
        }
        lastPos = curPos;
        lastRot = curRot;
    }

    //  copilot code
    private void DrawBoxCast(Vector3 start, Vector3 end, Vector3 halfExtents, Quaternion rotation)
    {
        Vector3[] startCorners = GetBoxCorners(start, halfExtents, rotation);
        Vector3[] endCorners = GetBoxCorners(end, halfExtents, rotation);
        Color debugColor = Color.red;

        DrawBoxEdges(startCorners, debugColor);
        DrawBoxEdges(endCorners, debugColor);

        for (int i = 0; i < startCorners.Length; i++)
        {
            Debug.DrawLine(startCorners[i], endCorners[i], debugColor, 2f);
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
    //  copilot code end

    virtual protected void OnRaycastHit(Collider other)
    {
        if (other.TryGetComponent<PlayerScript>(out PlayerScript player))
        {
            if (canDamage)
            {
                OnHitCharacter(player.gameObject);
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

}
