//引入list
using System.Collections.Generic;

[System.Serializable]
   public class WaveConfig
   {
       public int zombieCount;// 每波僵尸数量
    public float spawnInterval = 3f;// 每波间隔时间
}

   [System.Serializable]
   public class LevelConfig
   {
       public List<WaveConfig> waves = new List<WaveConfig>();// 每个关卡的波次配置
}
   