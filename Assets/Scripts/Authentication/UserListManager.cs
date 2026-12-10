
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UserListManager : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private GameObject userItemPrefab;
    [SerializeField] private UserDatabase userDatabase;
    [SerializeField] private AdminPanel adminPanel;

    private Image selectedImage;
    private Color selectedColor = new Color(0.5f, 0.7f, 1f, 1f);

    private void Awake()
    {
        // Загружаем данные из JSON
        bool loaded = UserDatabaseStorage.Load(userDatabase);

        // Если файла нет, создаём его на основе ScriptableObject
        if (!loaded)
        {
            UserDatabaseStorage.Save(userDatabase);
        }
    }

    private void Start()
    {
        UpdateUserList();
    }

    public void UpdateUserList()
    {
        // Очистить старые элементы
        foreach (Transform child in scrollRect.content.transform)
        {
            Destroy(child.gameObject);
        }

        // Создать элементы списка
        foreach (var user in userDatabase.users)
        {
            GameObject item = Instantiate(
                userItemPrefab,
                scrollRect.content
            );

            TMP_Text text = item.GetComponentInChildren<TMP_Text>();
            text.text = $"{user.username} : {user.role}";

            Button button = item.GetComponentInChildren<Button>();

            string selectedUsername = user.username;

            button.onClick.AddListener(() =>
            {
                if (selectedImage != null)
                {
                    selectedImage.color = Color.white;
                }

                adminPanel.SetUsername(selectedUsername);
            });
        }
    }
}
