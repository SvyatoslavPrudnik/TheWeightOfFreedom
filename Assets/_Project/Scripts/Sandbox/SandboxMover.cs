using UnityEngine;
using UnityEngine.InputSystem;

// Учебное перемещение объекта клавишами WASD (урок 2).
// В игре героя будет двигать контроллер из Starter Assets — этот скрипт только для песочницы.
[RequireComponent(typeof(Rigidbody))]
public class SandboxMover : MonoBehaviour
{
    // Скорость в метрах в секунду. В Unity 1 единица = 1 метр.
    [SerializeField] private float speed = 4f;

    // Ссылка на компонент физического тела на этом же объекте.
    private Rigidbody body;

    // Направление, которое игрок задаёт клавишами. Считываем в Update, применяем в FixedUpdate.
    private Vector3 moveDirection;

    // Awake вызывается раньше Start — сразу после создания объекта.
    // Здесь удобно находить компоненты, от которых зависит скрипт.
    private void Awake()
    {
        body = GetComponent<Rigidbody>();

        // Запрещаем физике опрокидывать капсулу: без этого она падала бы набок при столкновениях.
        body.constraints = RigidbodyConstraints.FreezeRotation;
    }

    // Update — каждый кадр. Ввод читаем здесь, чтобы не пропустить нажатия.
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        // Клавиатуры может не быть (например, подключён только геймпад).
        if (keyboard == null)
        {
            moveDirection = Vector3.zero;
            return;
        }

        float x = 0f; // влево-вправо
        float z = 0f; // вперёд-назад

        if (keyboard.aKey.isPressed) x -= 1f;
        if (keyboard.dKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed) z -= 1f;
        if (keyboard.wKey.isPressed) z += 1f;

        // normalized — длина вектора 1. Иначе по диагонали (W + D) объект ехал бы в 1,41 раза быстрее.
        moveDirection = new Vector3(x, 0f, z).normalized;
    }

    // FixedUpdate — шаг физики, по умолчанию 50 раз в секунду, независимо от FPS.
    // Всё, что двигает Rigidbody, делаем здесь.
    private void FixedUpdate()
    {
        Vector3 step = moveDirection * speed * Time.fixedDeltaTime;
        body.MovePosition(body.position + step);
    }
}
