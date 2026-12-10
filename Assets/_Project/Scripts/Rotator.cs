using UnityEngine;

// Вращает объект, к которому прикреплён, вокруг вертикальной оси.
// Учебный скрипт из урока 1: проверяет цепочку «скрипт → компиляция → компонент → игра».
public class Rotator : MonoBehaviour
{
    // Скорость в градусах в секунду.
    // [SerializeField] показывает приватное поле в Inspector и сохраняет его значение в сцене.
    [SerializeField] private float degreesPerSecond = 90f;

    // Вызывается один раз при старте игры, перед первым кадром.
    private void Start()
    {
        Debug.Log($"Rotator запущен на объекте {name}");
    }

    // Вызывается каждый кадр.
    private void Update()
    {
        // Time.deltaTime — время с прошлого кадра в секундах.
        // Благодаря ему скорость не зависит от FPS.
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
