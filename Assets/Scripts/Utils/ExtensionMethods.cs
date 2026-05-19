using UnityEngine;
using System;

namespace CloudBasedPetShelter.Utils
{
    public static class ExtensionMethods
    {
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            if (component == null)
            {
                component = gameObject.AddComponent<T>();
            }
            return component;
        }

        public static void DestroyChildren(this Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject.Destroy(parent.GetChild(i).gameObject);
            }
        }

        public static void SetActiveSafe(this GameObject gameObject, bool value)
        {
            if (gameObject != null)
            {
                gameObject.SetActive(value);
            }
        }

        public static string ToReadableString(this TimeSpan span)
        {
            return $"{span.Days}天 {span.Hours}小时 {span.Minutes}分钟";
        }

        public static string ToUnixTimestamp(this DateTime dateTime)
        {
            return ((long)(dateTime - new DateTime(1970, 1, 1)).TotalSeconds).ToString();
        }

        public static DateTime FromUnixTimestamp(this string timestamp)
        {
            return new DateTime(1970, 1, 1).AddSeconds(double.Parse(timestamp));
        }

        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }
    }
}
