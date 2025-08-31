using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;
using MVR.FileManagementSecure;
using MeshVR;
using UnityEngine.UI;

namespace JayJayWon
{
	public class ClothingItemPreset
    {
        public static void ClearCachedPresetTextures()
        {

        }

        public ClothingItemPreset(DAZClothingItem dci, string presetFilePath)
        {
        }
    }
	
	public class ClothItemPresetSelector
    {
        public static JSONStorableBool keepOpenJSB = new JSONStorableBool("keepOpen", true);
        public static JSONStorableString dciPresetNameJSS = new JSONStorableString("dciPresetName", "");
        public static string targetPerson;

        public ClothItemPresetSelector(GridsCanvas uiButtonCanvas)
        {
        }

        public void CreateUI()
        {
            
        }

        public void UpdateUI()
        {

        }

        public void DestoryUI()
        {

        }

        public void UpdateGazeTouchDistances()
        {

        }
        public float GetXYDistanceToScrollBar(Vector3 worldSpacePoint, float zThreshold)
        {
			return 0f;
        }

        public float GetScrollBarValue()
        {
            return (0f);
        }

        public void OffsetScrollBarValueByYMovement(float initialSBValue, Vector3 initialWorldSpacePoint, Vector3 currentWorldSpacePoint)
        {
        }

    }

    
	
	public class ACEPlusDisplay: ActiveClothingEditorDisplay
    {
        public int aceMode = ACEMode.original;
        public bool aceRealClothingFilterActive = true;

        public JSONStorableStringChooser personAtomNamesJSSC;
        public JSONStorableEnumStringChooser realClothingFilterJSEnum;

        public bool isGazeSelectedMode = false;
        public int gazeSelectedTargetType = LastViewedTargetType.lastViewedFemale;

        public ACEPlusDisplay(GridsCanvas uiButtonCanvas):base(uiButtonCanvas)
        {

        }

        public void RefreshPersonAtomNames()
        {

        }

        public void UpdateACE(string atomName, ActiveClothingList currentActiveClothing)
        {

        }


    }
    
	
    public class ActiveClothingEditorDisplay
    {
        public static Color grey = new Color(0.8f, 0.8f, 0.8f);

        public ActiveClothingEditorDisplay(GridsCanvas uiButtonCanvas)
        {
        }

        public float GetXYDistanceToScrollBar(Vector3 worldSpacePoint, float zThreshold)
        {
            return (0f);
        }

        public float GetScrollBarValue()
        {
            return (0f);
        }
        public void OffsetScrollBarValueByYMovement(float initialSBValue, Vector3 initialWorldSpacePoint, Vector3 currentWorldSpacePoint)
        {
        }
        public void UpdateACEGazeTouchDistances()
        {
        }
        public void AtomRemovedUpdate(string atomName)
        {
        }
        public void UpdateAtomNames(string oldName, string newName)
        {
        }
        
        public void UpdateACE(string atomName, ActiveClothingList currentActiveClothing)
        {          
        }
        public void CreateUI()
        {
            
        }     
       
        public void RefreshClothing(string atomName)
        {
        }
        
        public void DestroyUI()
        {
        }
    }
    public class ActiveClothingEditorItemDisplay
    {
        public GameObject _aceItemContainerImageGO;
        public UIDynamicToggle _aceItemSelectToggle;
        public UIDynamicButton _aceItemRemoveButton;
        public UIDynamicButton _aceItemUndressButton;

        public ActiveClothingEditorItemDisplay(GridsCanvas uiButtonCanvas, GameObject aceScrollListGO, Color panelColor)
        {
        }
        public void DestroyClothingItem()
        {
        }
    }

    static class PatreonFeatures
    {
        public const bool patreonContentEnabled = false;

        public static float CreateQLBButtons(SingleGridDisplay qlbGridDisplay, Vector2 qlbSize)
        {
            return -100f;
        }

        public static Vector2 GridSize(UIAButtonGrid buttonGrid)
        {
            return new Vector2(Mathf.Min(buttonGrid.gridColumns, 4),  Mathf.Min(buttonGrid.gridRows, 4));
        }

        public static bool GetNextFileSelection(FileReference fileRef, out string filePath, string lastSelectedFile, uFileBrowser.FileBrowserCallback callback)
        {
			filePath=fileRef.filePathJSString.val;;
			
            return true;
        }

        public static void GridLayoutFeature(List<string> buttonGridLayoutChoices)
        {
            buttonGridLayoutChoices = null;
        }

        public static int GetMergeClothingButtonState(Atom atom, FileReference fileRef)
        {
            return ButtonState.inactive;
        }
        public static int GetUndressClothingButtonState(Atom atom, FileReference fileRef)
        {
            return ButtonState.inactive;
        }

        public static void ClothingPresetActions(Atom atom, int mode, string presetFile, bool reverse)
        {
        }

        public static void RemoveTagClothingItems(Atom atom, Dictionary<DAZClothingItem, List<string>> activeClothingTags, List<String> tagsToRemove)
        {
        }
        public static void AppPresetSuppressScaleLoad(Atom atom, FileReference fileRef, bool mergeLoad)
        {
        }

        public static void SkinPresetDecalLoad(Atom atom, FileReference fileRef, SkinPresetDecalComponent skinPresetDecalComponent)
        {
        }
    }

}
