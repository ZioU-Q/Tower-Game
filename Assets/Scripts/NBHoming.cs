using UnityEngine;

public class RocketHoming : MonoBehaviour
{
    [Header("Ŀ������")]
    [Tooltip("���˵�Tag��Ĭ����Enemy")]
    [SerializeField] private string enemyTag = "Enemy";

    [Tooltip("���а뾶�����������Χ�Ͳ�׷����")]
    [SerializeField] private float searchRadius = 10f;

    [Header("��������")]
    [Tooltip("�����ٶ�")]
    [SerializeField] private float speed = 8f;

    [Tooltip("ת���ٶȣ���/�룩��ԽСת��ԽƮ")]
    [SerializeField] private float rotateSpeed = 180f;

    [Tooltip("��ͼ���������������ͷû��׼���з���͵����")]
    [SerializeField] private float spriteOffsetAngle = 0f;

    [Header("�߼�����")]
    [Tooltip("�Ƿ�Ԥ�е����ƶ�������Ƶĵ��˺����ã�")]
    [SerializeField] private bool usePrediction = false;

    [Tooltip("�ӵ����ʱ�䣬��ʱ�Զ�����")]
    [SerializeField] private float lifeTime = 5f;

    private Transform _target;
    private float _timer;

    private void Start()
    {
        _timer = lifeTime;
        FindTarget();
    }

    private void Update()
    {
        // ����ʱ����
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            gameObject.SetActive(false); // ����ö����
            // Destroy(gameObject);       // ������ö����
            return;
        }

        // Ŀ�궪ʧ��������
        if (_target == null)
        {
            FindTarget();
        }

        // ��Ŀ���ת�򲢳�Ŀ���
        if (_target != null)
        {
            Vector2 direction = GetDirectionToTarget();

            // ƽ��ת��
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + spriteOffsetAngle;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            // ����ǰ�������
            transform.position += transform.right * speed * Time.deltaTime;
        }
        else
        {
            // ûĿ���ֱ��
            transform.position += transform.right * speed * Time.deltaTime;
        }
    }

    /// <summary>
    /// ��ȡָ��Ŀ��ķ��򣨴�Ԥ�У�
    /// </summary>
    private Vector2 GetDirectionToTarget()
    {
        Vector2 targetPos = _target.position;

        // Ԥ�У����ݵ����ٶ�Ԥ��δ��λ��
        if (usePrediction)
        {
            Rigidbody2D rb = _target.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float distance = Vector2.Distance(transform.position, _target.position);
                float flightTime = distance / speed;
                targetPos += (Vector2)rb.linearVelocity * flightTime;
            }
        }

        return targetPos - (Vector2)targetPos;
    }

    /// <summary>
    /// �����з�Χ��������ĵ��ˣ�ͨ��Tag��
    /// </summary>
    private void FindTarget()
    {
        // �� OverlapCircleAll �ҳ���Χ��������ײ�壬������Layer
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRadius);

        float closestDistance = float.MaxValue;
        Transform closestTarget = null;

        foreach (var hit in hits)
        {
            // ֻ�ж� Tag
            if (!hit.CompareTag(enemyTag)) continue;

            float distance = Vector2.Distance(transform.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = hit.transform;
            }
        }

        _target = closestTarget;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ����Ҳ�� Tag �ж�
        if (collision.CompareTag(enemyTag))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(10); // ������Ըĳɴ�TowerData��ȡ
            }

            _target = null;
            gameObject.SetActive(false); // ����ö����
            // Destroy(gameObject);       // ������ö����
        }
    }

    // ����ظ���ʱ����״̬
    private void OnDisable()
    {
        _target = null;
    }

    // ��Scene��ͼ�ﻭ���з�Χ���������
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
    }
}