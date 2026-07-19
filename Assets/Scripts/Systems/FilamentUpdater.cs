using UnityEngine;
using VampireStudios.Systems.Data;


namespace VampireStudios.Systems
{
    public class FilamentUpdater : MonoBehaviour
    {
        private FilamentData filamentData;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            filamentData = GetComponent<FilamentData>();
        }

        // Update is called once per frame
        void Update()
        {
            if (int.Parse(filamentData.left.ToString().Trim()) <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}