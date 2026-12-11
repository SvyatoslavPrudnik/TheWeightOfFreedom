using UnityEngine;

// Учебный «наблюдатель» (урок 2): видит ли он цель?
// Три проверки по порядку: дистанция → угол → луч (не загорожена ли цель).
// Это заготовка зрения охранника, которое мы доведём до ума в уроке 5.
public class Watcher : MonoBehaviour
{
    // Кого высматриваем. Назначается в Inspector перетаскиванием объекта.
    [SerializeField] private Transform target;

    // Как далеко видит наблюдатель, в метрах.
    [SerializeField] private float viewDistance = 8f;

    // Половина угла обзора в градусах: 45 означает конус 90° (по 45° влево и вправо).
    // [Range] превращает поле в Inspector в ползунок.
    [SerializeField, Range(0f, 180f)] private float halfViewAngle = 45f;

    // Результат последней проверки. Другие скрипты могут читать, но не менять.
    public bool CanSeeTarget { get; private set; }

    private void Update()
    {
        bool canSeeNow = CheckVisibility();

        // Пишем в Console только в момент изменения, а не каждый кадр.
        if (canSeeNow != CanSeeTarget)
        {
            Debug.Log(canSeeNow ? "Цель замечена" : "Цель потеряна");
        }

        CanSeeTarget = canSeeNow;
    }

    private bool CheckVisibility()
    {
        if (target == null)
        {
            return false;
        }

        Vector3 origin = transform.position;

        // Вектор от наблюдателя к цели: «куда и насколько далеко».
        Vector3 toTarget = target.position - origin;

        // 1. Дистанция: длина вектора.
        float distance = toTarget.magnitude;
        if (distance > viewDistance)
        {
            return false;
        }

        // 2. Угол между направлением взгляда (forward — синяя ось объекта) и направлением на цель.
        float angle = Vector3.Angle(transform.forward, toTarget);
        if (angle > halfViewAngle)
        {
            return false;
        }

        // 3. Луч: пускаем его в сторону цели и смотрим, во что он врежется первым.
        if (Physics.Raycast(origin, toTarget.normalized, out RaycastHit hit, distance))
        {
            bool hitTarget = hit.transform == target || hit.transform.IsChildOf(target);
            if (!hitTarget)
            {
                // Между нами стоит препятствие. Красная линия видна в окне Scene во время игры.
                Debug.DrawLine(origin, hit.point, Color.red);
                return false;
            }
        }

        // Все три проверки пройдены — цель видна. Зелёная линия до цели.
        Debug.DrawLine(origin, target.position, Color.green);
        return true;
    }

    // Рисует границы конуса зрения в окне Scene (и в редакторе, и во время игры).
    // Gizmos — вспомогательная графика только для разработчика, в сборку игры не попадает.
    private void OnDrawGizmos()
    {
        Gizmos.color = CanSeeTarget ? Color.red : Color.yellow;

        Vector3 origin = transform.position;

        // Поворачиваем направление взгляда на ±halfViewAngle вокруг вертикальной оси.
        Vector3 leftEdge = Quaternion.Euler(0f, -halfViewAngle, 0f) * transform.forward;
        Vector3 rightEdge = Quaternion.Euler(0f, halfViewAngle, 0f) * transform.forward;

        Gizmos.DrawRay(origin, leftEdge * viewDistance);
        Gizmos.DrawRay(origin, rightEdge * viewDistance);
        Gizmos.DrawRay(origin, transform.forward * viewDistance);
    }
}
