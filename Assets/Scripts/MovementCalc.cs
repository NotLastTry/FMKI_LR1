using TMPro;
using UnityEngine;

public class MovementCalc : MonoBehaviour
{
    [Header("Параметры")]
    public Vector3 startPosition = Vector3.zero;
    public Vector3 startVelocity = Vector3.zero;
    public Vector3 acceleration = Vector3.zero; // (0,0,0) - ускорение равно 0
    public float targetTime = 5f;
    public Vector3 endPosition;

    [Header("Объъект")]
    public GameObject movingObject;

    [Header("UI")]    
    public TMP_InputField velocityText;
    public TMP_InputField targetTimeText;
    public TMP_InputField startPositionText;
    public TMP_InputField endPositionText;
    public TMP_InputField distanceText;

    [Header("Состояние")]
    public bool isMoving = false;

    private float currentTime = 0f;
    private float totalPath = 0f;

    private void Start()
    {
        startPosition = movingObject.transform.position;
        targetTimeText.onValueChanged.AddListener(UpdateTime);
        if (velocityText != null) velocityText.text = $"{startVelocity:F0}";
        if (targetTimeText != null) targetTimeText.text = $"{targetTime}";
    }

    private void Update()
    {
        ResetCalc();
        MovementToggle();
        MovementCalcs();
    }

    public void MovementToggle()
    {
        if (Input.GetKeyDown(KeyCode.E)) isMoving = !isMoving;        
    }

    private void MovementCalcs()
    {
        if (isMoving == true && currentTime < targetTime)
        {
            Vector3 posBefore = movingObject.transform.position;

            currentTime += Time.deltaTime;

            Vector3 newPos = startPosition + startVelocity * currentTime + 0.5f * acceleration * currentTime * currentTime;

            movingObject.transform.position = newPos;

            Vector3 currentVelocity = startVelocity + acceleration * currentTime;
            velocityText.text = $"{currentVelocity}";

            totalPath += Distance(posBefore, newPos);

            string output = $"Время: {currentTime:F2} с\n" +
                            $"Позиция: X={newPos.x:F2} Y={newPos.y:F2} Z={newPos.z:F2}\n" +
                            $"Скорость: Vx={currentVelocity.x:F2} Vy={currentVelocity.y:F2} Vz={currentVelocity.z:F2}\n" +
                            $"Пройденный путь: {totalPath:F2}";
            Debug.Log(output);
            distanceText.text = $"{totalPath:F2}";
            endPositionText.text = $"{newPos}";


        }
        else if (isMoving == true && currentTime >= targetTime)
        {
            isMoving = false;
            Debug.Log($"Движение завершено. Итоговый путь: {totalPath:F2}");
        }
    }

    private void ResetCalc()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            isMoving = false;
            ResetParameters();
            movingObject.transform.position = startPosition;
        }
    }

    

    private void ResetParameters()
    {
        currentTime = 0;
        totalPath = 0;
        startPosition = Vector3.zero;
        endPosition = Vector3.zero;

        startPositionText.text = string.Empty;
        endPositionText.text = string.Empty ;
        velocityText.text = string.Empty ;
        if (distanceText != null)
        {
            distanceText.text = string.Empty;
        }
    }
    private void UpdateTime(string newValue)
    {
        if (float.TryParse(newValue, out float result))
        {
            targetTime = result;
            Debug.Log("Переменная обновлена: " + targetTime);
        }
    }

    float Distance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dy = a.y - b.y;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public Vector3 GetVectorFromInput(TMP_InputField inputField)
    {
        string text = inputField.text;
        char[] separators = new char[] { ',', ' ', '(', ')' };
        string[] parts = text.Split(separators, System.StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 3)
        {
            if (float.TryParse(parts[0], out float x) &&
                float.TryParse(parts[1], out float y) &&
                float.TryParse(parts[2], out float z))
            {
                return new Vector3(x, y, z);
            }
            else
            {
                Debug.Log("Ошибка преобразования чисел. Проверьте формат (используйте точки для дробей).");
            }
        }
        else
        {
            Debug.Log("Введите ровно три числа, разделённых запятыми или пробелами.");
        }

        return Vector3.zero; 
    }

    public void OnSubmitStartPos(TMP_InputField inputField)
    {
        Vector3 vector = GetVectorFromInput(inputField);
        Debug.Log("Получена начальная координата: " + vector);
        startPosition = vector;
        movingObject.transform.position = startPosition;
    }
    public void OnSubmitVelocity(TMP_InputField inputField)
    {
        Vector3 vector = GetVectorFromInput(inputField);
        Debug.Log("Получена скорость: " + vector);
        startVelocity = vector;
    }
    public void OnSubmitAccel(TMP_InputField inputField)
    {
        Vector3 vector = GetVectorFromInput(inputField);
        Debug.Log("Получено ускорение: " + vector);
        acceleration = vector;
    }

}
