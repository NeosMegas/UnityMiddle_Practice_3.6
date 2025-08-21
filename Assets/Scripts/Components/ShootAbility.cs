using Assets.Scripts.Components.Interfaces;
using Unity.Entities;
using UnityEngine;

public class ShootAbility : MonoBehaviour, IAbility
{
    public GameObject bullet;
    public float shootDelay;
    public Transform shootPoint;
    //private EntityManager entityManager;
    //private BlobAssetStore blobAssetStore;
    //private Entity bulletEntity;

    private float shootTime = float.MinValue;

    //private void Awake()
    //{
    //    entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    //    blobAssetStore = new BlobAssetStore();
    //    GameObjectConversionSettings settings = GameObjectConversionSettings.FromWorld(World.DefaultGameObjectInjectionWorld, blobAssetStore);
    //    bulletEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(bullet, settings);
    //}

    public void Execute()
    {
        if (Time.time < shootTime + shootDelay) return;
        shootTime = Time.time;
        if (bullet != null && shootPoint!= null)
        {
            GameObject newBullet = Instantiate(bullet, shootPoint.position, shootPoint.rotation);
            //Entity newBulletEntity = entityManager.Instantiate(bulletEntity);
        }
        else
            Debug.LogError("[ShootAbility]: No bullet or shootPoint prefab link.");
    }

    //private void OnDestroy()
    //{
    //    blobAssetStore.Dispose();
    //}

}
