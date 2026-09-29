using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class PlayerTargeting : MonoBehaviour
{
    public class PlayerTargeting : MonoBehaviour
    {
        public InputActionReference cycleTargetAction;

        private List<EnemyTarget> enemies = new List<EnemyTarget>();

        private int currentTargetIndex = -1;

        public EnemyTarget CurrentTarget
        {
            get
            {
                if (currentTargetIndex >= 0 && currentTargetIndex < enemies.Count)
                {
                    return enemies[currentTargetIndex];
                }
                return null;
            }
            
            return enemies[currentTargetIndex];
        }
    }

    void Start()
    {
        RefreshTargets();
    }

    void Update()
    {
        if (cycleTargetAction.action.triggered)
        {
            CycleTarget();
        }
    }

    public void RefreshTargets()
    {
        enemies.Clear();

        EnemyTarget[] foundTargets = FindObjectsByType<EnemyTarget>(FindOnjectsInactive.Include);

        enemies.AddRange(foundTargets);

    }

    public void CycleTarget()
    {
        if (EventModifiers.Count == 0)
        {
            return;
        }

        currentIndex++;
        if (currentIndex >= EventModifiers.Count)
        {
            currentIndex = 0;
        }

        Debug.Log ("Target ")
    }
}
