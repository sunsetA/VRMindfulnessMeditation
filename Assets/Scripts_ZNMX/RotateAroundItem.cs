using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ZhengNianMX 
{
    /*转为UTF-8*/
    public class RotateAroundItem : BaseInteractableItem
    {
        public float amplitude = 1.0f;        // 波动幅度
        public float baseFrequency = 1.0f;    // 基础频率
        public float randomness = 0.5f;       // 随机度

        private float startTime;
        private float randomOffset;

        private Vector3 originPosition;

        [Header("Y轴移动的随机区间")]
        public float RandomLength = 5;

        [Header("X轴移动的距离")]
        public float XLength = 10;
        void Start()
        {
            // 为每个对象生成唯一的随机偏移值
            randomOffset = Random.Range(-1f * RandomLength, RandomLength) * Mathf.PI * 2;
            amplitude = Random.Range(-1f * RandomLength, RandomLength);
            originPosition = this.transform.localPosition;
        }

        void Update()
        {
            UpdateEvent();
        }

        public void UpdateEvent()
        {
            // 计算对象的原始X坐标（从左到右的位置）
            float xPosition = transform.position.x;

            // 基于X坐标、时间和随机偏移计算波动
            float frequency = baseFrequency + (xPosition * randomness * 0.1f);
            float timeFactor = (Time.time - startTime) * frequency;

            // 使用sin函数计算Y轴偏移
            float yOffset = amplitude * Mathf.Sin(timeFactor + randomOffset);

            // 应用偏移到对象位置
            transform.localPosition = new Vector3(
                transform.localPosition.x,
                originPosition.y + yOffset,
                transform.localPosition.z
            );
            transform.localPosition += new Vector3(XLength * 0.002f, 0, 0);
        }
    }

}
