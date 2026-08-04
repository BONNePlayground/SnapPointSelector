using SonsSdk;
using HarmonyLib;
using Construction;
using UnityEngine;

namespace SnapSelectorMod;

public class SnapSelectorMod : SonsMod
{
    public SnapSelectorMod()
    {
        // Uncomment this to automatically apply harmony patches in your assembly.
        HarmonyPatchAll = true;
        OnWorldUpdatedCallback = OnWorldUpdate;
    }
    
    
    protected override void OnInitializeMod()
    {
        // Do your early mod initialization which doesn't involve game or sdk references here
        Config.Init();
    }
    
    
    protected override void OnSdkInitialized()
    {
    }

    
    protected override void OnGameStart()
    {
        // This is called once the player spawns in the world and gains control.
    }
    
    /**
     * This method updates in which direction next snap point should be locate.
     */
    public void OnWorldUpdate()
    {
        if (!Input.GetKey(Config.CycleSnapKey.Value)) 
        {
            return;
        }
        
        float wheel = Input.mouseScrollDelta.y;
        
        if (wheel > 0f)
        {
            _pendingScroll = 1;
        }
        else if (wheel < 0f)
        {
            _pendingScroll = -1;
        }
    }
    
    
    /**
     * This class manages snap point selection.
     */
    [HarmonyPatch(typeof(ConstructionManager.SnapPointLookupOperation), nameof(ConstructionManager.SnapPointLookupOperation.TryFindPredictedTarget))]
    public class SnapSelectorPatch
    {
        public static void Postfix(
            Il2CppSystem.Collections.Generic.List<PredictedTarget> targetList,
            bool validateHeldItem,
            ref PredictedTarget target,
            ref bool __result)
        {
            if (!__result)
            {
                return;
            }

            if (target == null || targetList == null || targetList.Count <= 0)
            {
                _selectedTarget = null;
                return;
            }

            var scroll = _pendingScroll;
            _pendingScroll = 0;

            // Re-locate our previous selection in THIS frame's list, not by index.
            var curIndex = FindTargetIndex(targetList, _selectedTarget);

            if (scroll == 0)
            {
                if (curIndex < 0)
                {
                    // Reset target as stored one is not listed anymore.
                    _selectedTarget = null;
                }
                else
                {
                    // Return last selected target element
                    target = _selectedTarget;
                }

                return;
            }
            
            if (curIndex < 0)
            {
                // Get current item index to start position sweeping from it
                curIndex = FindTargetIndex(targetList, target);
            }

            if (curIndex < 0)
            {
                // Target is not listed. Reset and exit
                _selectedTarget = null;
                return;
            }

            var direction = Math.Sign(scroll);
            var startIndex = curIndex;

            do
            {
                curIndex += direction;

                if (curIndex >= targetList.Count)
                {
                    curIndex = 0;
                }
                else if (curIndex < 0)
                {
                    curIndex = targetList.Count - 1;
                }

                if (targetList[curIndex] == null)
                {
                    // Element is null, find next valid item
                    continue;
                }
                
                _selectedTarget = targetList[curIndex];
                break;
            } while (startIndex != curIndex);
            
            
            if (_selectedTarget != null)
            {
                // Our new selected target
                target = _selectedTarget;
            }
        }

        
        /**
         * This method finds index for target in the given list
         */
        private static int FindTargetIndex(Il2CppSystem.Collections.Generic.List<PredictedTarget> list, PredictedTarget target)
        {
            if (list == null || target == null)
            {
                return -1;
            }

            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                if (item != null && item.Equals(target))
                {
                    
                    return i;
                }
            }

            return -1;
        }
        
        /**
         * Currently selected display target
         */
        private static PredictedTarget _selectedTarget = null;
    }
    
    
    /**
     * This variable stores current scroll direction
     */
    private static int _pendingScroll;
}