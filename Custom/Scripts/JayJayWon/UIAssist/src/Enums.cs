using UnityEngine;
using System.Collections.Generic;
using System.Linq;


namespace JayJayWon
{
    public static class EnumManifest
    {
        private static Dictionary<string, List<int>> enumManifestDict;
        private static Dictionary<string, string> enumValStoreValDict;
        private static Dictionary<string, string> enumValAltDisplayValDict;
        private static Dictionary<string, int> storeValEnumValDict;
        private static Dictionary<string, int> altDisplayValEnumValDict;

        static EnumManifest()
        {
            enumManifestDict = new Dictionary<string, List<int>>();
            enumValStoreValDict = new Dictionary<string, string>();
            enumValAltDisplayValDict = new Dictionary<string, string>();
            storeValEnumValDict = new Dictionary<string, int>();
            altDisplayValEnumValDict = new Dictionary<string, int>();
        }

        static private void AddEnum(string enumName, int enumVal)
        {
            string enumValKey = EnumValKey(enumName, enumVal);
            if (!enumManifestDict.ContainsKey(enumName)) enumManifestDict.Add(enumName, new List<int>());
            if (!enumManifestDict[enumName].Contains(enumVal)) enumManifestDict[enumName].Add(enumVal);
            else SuperController.LogError("UIAssist.EnumManifest.AddEnum 1: Attempt to add existing enumeration value - " + enumValKey);
        }

        static private string EnumValKey(string enumName, int enumVal)
        {
            return enumName + "." + enumVal.ToString();
        }
        static private string EnumLabelKey(string enumName, string enumLabel)
        {
            return enumName + "." + enumLabel;
        }

        static public void AddEnum(string enumName, int enumVal, string storeValLabel)
        {
            AddEnum(enumName, enumVal);
            string enumValKey = EnumValKey(enumName, enumVal);
            string enumStoreLabelKey = EnumLabelKey(enumName, storeValLabel);
            if (!enumValStoreValDict.ContainsKey(enumName))
            {
                enumValStoreValDict.Add(enumValKey, storeValLabel);
                storeValEnumValDict.Add(enumStoreLabelKey,enumVal);
            }
            else SuperController.LogError("UIAssist.EnumManifest.AddEnum 2: Attempt to add existing enumeration value - " + enumValKey);
        }

        static public void AddEnum(string enumName, int enumVal, string storeValLabel, string altLabel)
        {
            AddEnum(enumName, enumVal, storeValLabel);
            string enumValKey = EnumValKey(enumName, enumVal);
            string enumAltLabelKey = EnumLabelKey(enumName, altLabel);
            if (altLabel != null)
            {
                if (!enumValAltDisplayValDict.ContainsKey(enumName))
                {
                    enumValAltDisplayValDict.Add(enumValKey, altLabel);
                    altDisplayValEnumValDict.Add(enumAltLabelKey, enumVal);
                }
                else SuperController.LogError("UIAssist.EnumManifest.AddEnum 3: Attempt to add existing enumeration value - " + enumValKey);
            }

        }

        static public bool Exists(string enumName, int enumVal)
        {
            if (!enumManifestDict.ContainsKey(enumName)) return false;
            if (!enumManifestDict[enumName].Contains(enumVal)) return false;
            return (true);
        }

        static public string GetDisplayVal(string enumName, int enumVal)
        {
            string enumValKey = EnumValKey(enumName, enumVal);
            if (Exists(enumName, enumVal))
            {
                if (enumValAltDisplayValDict.ContainsKey(enumValKey)) return enumValAltDisplayValDict[enumValKey];
                if (enumValStoreValDict.ContainsKey(enumValKey)) return enumValStoreValDict[enumValKey];
            }
            else SuperController.LogError("UIAssist.EnumManifest.GetLabel: Attempt to retrieve display val for non-existing enumeration value - " + enumValKey);
            return ("");
        }
        static public string GetStoreVal(string enumName, int enumVal)
        {
            string enumValKey = EnumValKey(enumName, enumVal);
            if (Exists(enumName, enumVal))
            {
                if (enumValStoreValDict.ContainsKey(enumValKey)) return enumValStoreValDict[enumValKey];
            }
            else SuperController.LogError("UIAssist.EnumManifest.GetStoreVal: Attempt to retrieve Store Value for non-existing enumeration value - " + enumValKey);
            return ("");
        }


        static public int GetEnumValFromStoreVal(string enumName, string storeValLabel)
        {
            string enumStoreLabelKey = EnumLabelKey(enumName, storeValLabel);
            if (storeValEnumValDict.ContainsKey(enumStoreLabelKey)) return storeValEnumValDict[enumStoreLabelKey];
            else SuperController.LogError("UIAssist.EnumManifest.GetEnumValFromStoreVal: Attempt to retrieve enumeration Value for non-existing enumeration Label - " + enumStoreLabelKey);
            return (-1);
        }

        static public int GetEnumValFromDisplayVal(string enumName, string displayVal)
        {
            string enumStoreLabelKey = EnumLabelKey(enumName, displayVal);
            if (altDisplayValEnumValDict.ContainsKey(enumStoreLabelKey)) return altDisplayValEnumValDict[enumStoreLabelKey];
            else if (storeValEnumValDict.ContainsKey(enumStoreLabelKey)) return storeValEnumValDict[enumStoreLabelKey];
            else SuperController.LogError("UIAssist.EnumManifest.GetEnumValFromDisplayVal: Attempt to retrieve enumeration Value for non-existing enumeration Display Val - " + enumStoreLabelKey);
            return (-1);
        }

        public static List<string> GetDisplayValList(string enumName)
        {
            List<string> displayVals = new List<string>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (KeyValuePair<string, string> kvp in enumValStoreValDict)
                {
                    if (kvp.Key.StartsWith(enumName + "."))
                    {
                        if (enumValAltDisplayValDict.ContainsKey(kvp.Key)) displayVals.Add(enumValAltDisplayValDict[kvp.Key]);
                        else displayVals.Add(enumValStoreValDict[kvp.Key]);
                    }
                }
            }

            return (displayVals);
        }

        public static List<int> GetEnumsList(string enumName)
        {
            if (enumName == null) return null;
            List<int> enums = new List<int>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (int enumVal in enumManifestDict[enumName])
                {
                    
                    enums.Add(enumVal);
                }
            }

            return (enums);
        }
        public static SortedDictionary<int,string> GetEnumsDisplayValDict(string enumName)
        {
            if (enumName == null) return null;
            SortedDictionary<int,string> enumsDict = new SortedDictionary<int, string>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (int enumVal in enumManifestDict[enumName])
                {
                    enumsDict.Add(enumVal, GetDisplayVal(enumName, enumVal));
                }
            }

            return (enumsDict);
        }

        public static Dictionary<int, string> GetEnumsStoreValDict(string enumName)
        {
            if (enumName == null) return null;
            Dictionary<int, string> enumsDict = new Dictionary<int, string>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (int enumVal in enumManifestDict[enumName])
                {
                    enumsDict.Add(enumVal, GetStoreVal(enumName, enumVal));
                }
            }

            return (enumsDict);
        }

        public static Dictionary<string, int> GetStoreValEnumsDict(string enumName)
        {
            if (enumName == null) return null;
            Dictionary<string, int> enumsDict = new Dictionary<string, int>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (int enumVal in enumManifestDict[enumName])
                {
                    enumsDict.Add(GetStoreVal(enumName, enumVal), enumVal);
                }
            }

            return (enumsDict);
        }
        public static Dictionary<string, int> GetDisplayValEnumsDict(string enumName)
        {
            if (enumName == null) return null;
            Dictionary<string, int> enumsDict = new Dictionary<string, int>();
            if (enumManifestDict.ContainsKey(enumName))
            {
                foreach (int enumVal in enumManifestDict[enumName])
                {
                    enumsDict.Add(GetDisplayVal(enumName, enumVal), enumVal);
                }
            }

            return (enumsDict);
        }

    }

    public static class RealClothingFilter
    {
        public const int real = 1;
        public const int notReal = 2;
        public const int both = 3;

        public static string enumManifestName
        {
            get { return "RealClothingFilter"; }
        }
        static RealClothingFilter()
        {
            EnumManifest.AddEnum(enumManifestName, real, "Only Real");
            EnumManifest.AddEnum(enumManifestName, notReal, "Not Real");
            EnumManifest.AddEnum(enumManifestName, both, "Both");

        }
    }

    public static class LeftRight
    {
        public const int left = 1;
        public const int right = 2;
        public const int both = 3;
        public const int neither = 4;

        public static string enumManifestName
        {
            get { return "LeftRight"; }
        }
        static LeftRight()
        {
            EnumManifest.AddEnum(enumManifestName, left,"Left");
            EnumManifest.AddEnum(enumManifestName, right, "Right");
            EnumManifest.AddEnum(enumManifestName, both, "Both");
            EnumManifest.AddEnum(enumManifestName, neither, "Neither");
        }
    }

    public static class MultiOccurSelect
    {
        public const int allOccurences = 1;
        public const int firstOccurence = 2;
        public const int lastOccurence = 3;
        public const int allButFirstOccurence = 4;
        public const int allButLastOccurence = 5;

        public static string enumManifestName
        {
            get { return "MultiOccurSelect"; }
        }

        static MultiOccurSelect()
        {
            EnumManifest.AddEnum(enumManifestName, allOccurences, "All occurences");
            EnumManifest.AddEnum(enumManifestName, firstOccurence, "First occurence");
            EnumManifest.AddEnum(enumManifestName, lastOccurence, "Last occurence");
            EnumManifest.AddEnum(enumManifestName, allButFirstOccurence, "All but first occurence");
            EnumManifest.AddEnum(enumManifestName, allButLastOccurence, "All but last occurence");
        }
    }

    public static class UIHelpExpandMode
    {
        public const int minimized = 1;
        public const int half = 2;
        public const int full = 3;

        public static string enumManifestName
        {
            get { return "UIHelpExpandMode"; }
        }
        static UIHelpExpandMode()
        {
            EnumManifest.AddEnum(enumManifestName, minimized, "minimized");
            EnumManifest.AddEnum(enumManifestName, half, "half");
            EnumManifest.AddEnum(enumManifestName, full, "full");

        }
    }


    public static class CGTNameFilterTypes
    {
        public const int startsWith = 1;
        public const int endsWith = 2;
        public const int contains = 3;
        public const int none = 4;

        public static string enumManifestName
        {
            get { return "CGTNameFilterTypes"; }
        }
        static CGTNameFilterTypes()
        {
            EnumManifest.AddEnum(enumManifestName, startsWith, "Starts with...");
            EnumManifest.AddEnum(enumManifestName, endsWith, "Ends with...");
            EnumManifest.AddEnum(enumManifestName, contains, "Contains...");
            EnumManifest.AddEnum(enumManifestName, none, "None");
        }
    }
    public static class GameControlUIModes
    {
        public const int desktopHUD = 1;
        public const int vrHUD = 2;
        public const int vrStatic = 3;
        public const int vrWrist = 4;
        public const int vrVAMUI = 5;
    }

    public static class NearestUIButtonType
    {
        public const int none = 1;
        public const int grid = 2;
        public const int nonGrid = 3;
    }

    public static class GameControlDisplayModes
    {
        public const int standard = 1;
        public const int ace = 2;
        public const int edit = 3;
        public const int atomSelect = 4;
        public const int clothItemPresetSelect = 5;
        public const int externalButtonProviders = 6;
    }

    public static class MorphGenderTypes
    {
        public const int femaleMorphs = 1;
        public const int maleMorphs = 2;


        public static string enumManifestName
        {
            get { return "MorphGenderTypes"; }
        }
        static MorphGenderTypes()
        {
            EnumManifest.AddEnum(enumManifestName, femaleMorphs, "Female Morphs");
            EnumManifest.AddEnum(enumManifestName, maleMorphs, "Male Morphs");
        }
    }

    public static class MorphZeroTypes
    {
        public const int all = 1;
        public const int morph = 2;
        public const int pose =3;
        public const int nearZero1 = 4;
        public const int nearZero5 = 5;


        public static string enumManifestName
        {
            get { return "MorphZeroTypes"; }
        }
        static MorphZeroTypes()
        {
            EnumManifest.AddEnum(enumManifestName, all, "All Morphs");
            EnumManifest.AddEnum(enumManifestName, morph, "Non-Pose Morphs");
            EnumManifest.AddEnum(enumManifestName, pose, "Pose Morphs");
            EnumManifest.AddEnum(enumManifestName, nearZero1, "Near Zero (0.01)");
            EnumManifest.AddEnum(enumManifestName, nearZero5, "Near Zero (0.05)");
        }
    }

    public static class ClothingGenderTypes
    {
        public const int femaleClothing = 1;
        public const int maleClothing = 2;


        public static string enumManifestName
        {
            get { return "ClothingGenderTypes"; }
        }
        static ClothingGenderTypes()
        {
            EnumManifest.AddEnum(enumManifestName, femaleClothing, "Female");
            EnumManifest.AddEnum(enumManifestName, maleClothing, "Male");

        }
    }

    public static class GenderTypes
    {
        public const int femaleOnly = 1;
        public const int maleOnly = 2;
        public const int any = 3;

        public static string enumManifestName
        {
            get { return "GenderTypes"; }
        }
        static GenderTypes()
        {
            EnumManifest.AddEnum(enumManifestName, femaleOnly, "Female only");
            EnumManifest.AddEnum(enumManifestName, maleOnly, "Male only");
            EnumManifest.AddEnum(enumManifestName, any, "Any");
        }
    }

    public static class BoolToggle
    {
        public const int setTrue = 1;
        public const int setFalse = 2;
        public const int toggle = 3;

        public static string enumManifestName
        {
            get { return "BoolToggle"; }
        }
        static BoolToggle()
        {
            EnumManifest.AddEnum(enumManifestName, setTrue, "True","Set On");
            EnumManifest.AddEnum(enumManifestName, setFalse, "False","Set Off");
            EnumManifest.AddEnum(enumManifestName, toggle, "Toggle","Toggle On/Off");
        }
    }


    public static class VRHandControl
    {
        public const int leftHand = 1;
        public const int rightHand = 2;
        public const int vamUI = 3;
        public const int disabled = 4;

        public static string enumManifestName
        {
            get { return "VRHandControl"; }
        }
        static VRHandControl()
        {
            EnumManifest.AddEnum(enumManifestName, leftHand, "Left Hand");
            EnumManifest.AddEnum(enumManifestName, rightHand,"Right Hand");
            EnumManifest.AddEnum(enumManifestName, vamUI, "VAM UI");
            EnumManifest.AddEnum(enumManifestName, disabled,"Disabled");
        }
    }

    public static class VRPinMode
    {
        public const int staticMode =1;
        public const int hudLMode = 2;
        public const int hudRMode = 3;
        public const int hudCustomMode = 4;
        public const int disabled = 5;

        public static string enumManifestName
        {
            get { return "VRPinMode"; }
        }

        static VRPinMode()
        {
            EnumManifest.AddEnum(enumManifestName, staticMode, "Static");
            EnumManifest.AddEnum(enumManifestName, hudLMode, "HUD (Left)");
            EnumManifest.AddEnum(enumManifestName, hudRMode, "HUD (Right)");
            EnumManifest.AddEnum(enumManifestName, hudCustomMode, "HUD (Custom)");
            EnumManifest.AddEnum(enumManifestName, disabled, "Disabled");
        }
    }

    public static class VAMUIattachPosition
    {
        public const int leftBottom = 1;
        public const int rightBottom = 2;

        public static string enumManifestName
        {
            get { return "VAMUIattachPosition"; }
        }

        static VAMUIattachPosition()
        {
            EnumManifest.AddEnum(enumManifestName, leftBottom,"Left Bottom", "Left of VAM UI");
            EnumManifest.AddEnum(enumManifestName, rightBottom,"Right Bottom", "Right of VAM UI");
     
        }
    }

    public static class VRGazeUIControlMode
    {
        public const int wristUIOnly = 1;
        public const int wristAndPinnedUI = 2;
        public const int disabled = 3;

        public static string enumManifestName
        {
            get { return "VRGazeUIControlMode"; }
        }

        static VRGazeUIControlMode()
        {
            EnumManifest.AddEnum(enumManifestName, wristUIOnly, "Wrist UI Only");
            EnumManifest.AddEnum(enumManifestName, wristAndPinnedUI, "Wrist & Pinned UI");
            EnumManifest.AddEnum(enumManifestName, disabled, "Disabled");
        }
    }

    public static class ButtonUIMode
    {
        public const int noMode = 0;
        public const int repositionButtonMode = 1;
        public const int repositionButtonOpMode = 2;
        public const int copyButtonOpMode = 3;
        public const int deleteButtonOpMode = 4;
        public const int copyButtonMode = 5;
        public const int clearButtonMode = 6;
    }

    public static class GridUIMode
    {
        public const int noMode = 0;
        public const int repositionGridMode = 1;
        public const int deleteGridMode = 2;
    }

    public static class TestSpawnMode
    {
        public const int teleportAtomMode = 1;
        public const int spawnAtomMode = 2;
    }

    public static class ButtonState
    {
        public const int inactive = 1;
        public const int active = 2;
    }

    public static class ButtonStateTranistion
    {
        public const int onActivate = 1;
        public const int onDeactivate = 2;
        public const int onBoth = 3;

        public static string enumManifestName
        {
            get { return "ButtonStateTranistion"; }
        }
        static ButtonStateTranistion()
        {
            EnumManifest.AddEnum(enumManifestName, onActivate, "On Activate");
            EnumManifest.AddEnum(enumManifestName, onDeactivate, "On Deactivate");
            EnumManifest.AddEnum(enumManifestName, onBoth, "On Activate & Deactivate");
        }
    }


    public static class TopUITabs
    {
        public const int buttonSetup = 1;
        public const int functionSetup = 2;
        public const int loadConfig = 3;
        public const int saveConfig = 4;
        public const int tools = 5;
        public const int settings = 6;

    }


    public static class ClothingActionMode
    {
        public const int undress = 1;
        public const int resetSim = 2;
        public const int remove = 3;
        public const int merge = 4;

    }

    public static class LastViewedTargetType
    {
        public const int lastViewedPerson = 1;
        public const int lastViewedFemale = 2;
        public const int lastViewedMale = 3;
        public const int lastViewedAtom = 4;
        public const int lastViewedNonPerson = 5;

        public static string enumManifestName
        {
            get { return "LastViewedTarget"; }
        }
        static LastViewedTargetType()
        {
            EnumManifest.AddEnum(enumManifestName, lastViewedPerson,"Last viewed Person");
            EnumManifest.AddEnum(enumManifestName, lastViewedFemale, "Last viewed Female");
            EnumManifest.AddEnum(enumManifestName, lastViewedMale, "Last viewed Male");
            EnumManifest.AddEnum(enumManifestName, lastViewedAtom, "Last viewed Atom");
            EnumManifest.AddEnum(enumManifestName, lastViewedNonPerson, "Last viewed Non-Person Atom");
        }

        public static List<string> storeValList
        {
            get
            {
                return (EnumManifest.GetEnumsStoreValDict(enumManifestName).Values.ToList());
            }
        }
    }

    public static class LastSelectedTargetType
    {
        public const int lastSelectedPerson = 1;
        public const int lastSelectedFemale = 2;
        public const int lastSelectedMale = 3;
        public const int lastSelectedAtom = 4;
        public const int lastSelectedNonPerson = 5;

        public static string enumManifestName
        {
            get { return "LastSelectedTarget"; }
        }
        static LastSelectedTargetType()
        {
            EnumManifest.AddEnum(enumManifestName, lastSelectedPerson, "Last selected Person");
            EnumManifest.AddEnum(enumManifestName, lastSelectedFemale, "Last selected Female");
            EnumManifest.AddEnum(enumManifestName, lastSelectedMale, "Last selected Male");
            EnumManifest.AddEnum(enumManifestName, lastSelectedAtom, "Last selected Atom");
            EnumManifest.AddEnum(enumManifestName, lastSelectedNonPerson, "Last selected Non-Person Atom");
        }
        public static List<string> storeValList
        {
            get
            {
                return (EnumManifest.GetEnumsStoreValDict(enumManifestName).Values.ToList());
            }
        }
    }
    public static class AllAtomsTargetType
    {
        public const int allPersonAtoms = 1;
        public const int allFemaleAtoms = 2;
        public const int allMaleAtoms = 3;
        public const int allAtoms = 4;
        public const int allNonPersonAtoms = 5;

        public static string enumManifestName
        {
            get { return "AllAtomsTarget"; }
        }
        static AllAtomsTargetType()
        {
            EnumManifest.AddEnum(enumManifestName, allPersonAtoms, "All People");
            EnumManifest.AddEnum(enumManifestName, allFemaleAtoms, "All Females");
            EnumManifest.AddEnum(enumManifestName, allMaleAtoms, "All Males");
            EnumManifest.AddEnum(enumManifestName, allAtoms, "All Atoms");
            EnumManifest.AddEnum(enumManifestName, allNonPersonAtoms, "All Non-Person Atoms");
        }
        public static List<string> storeValList
        {
            get
            {
                return (EnumManifest.GetEnumsStoreValDict(enumManifestName).Values.ToList());
            }
        }
    }

    public static class UserChosenTargetType
    {
        public const int personAtoms = 11;
        public const int femaleAtoms = 12;
        public const int maleAtoms = 13;
        public const int anyAtoms = 14;
        public const int nonPersonAtoms = 15;

        public static string enumManifestName
        {
            get { return "UserChosenTarget"; }
        }
        static UserChosenTargetType()
        {
            EnumManifest.AddEnum(enumManifestName, personAtoms, "Person Atoms");
            EnumManifest.AddEnum(enumManifestName, femaleAtoms, "Female Atoms");
            EnumManifest.AddEnum(enumManifestName, maleAtoms, "Male Atoms");
            EnumManifest.AddEnum(enumManifestName, anyAtoms, "Any Atoms");
            EnumManifest.AddEnum(enumManifestName, nonPersonAtoms, "Non Person Atoms");
        }
        public static List<string> storeValList
        {
            get
            {
                return (EnumManifest.GetEnumsStoreValDict(enumManifestName).Values.ToList());
            }
        }
    }

    public static class PluginVariableType
    {
        public const int vBool = 1;
        public const int vFloat = 2;
        public const int vString = 3;
        public const int vStringChooser = 4;
        public const int vURL = 5;
        public const int vColor = 6;
        public const int vNone = 7;
        public const int vAll = 8;
        public const int vAction = 9;

        public static string enumManifestName
        {
            get { return "PluginVariableType"; }
        }
        static PluginVariableType()
        {
            EnumManifest.AddEnum(enumManifestName, vBool, "BOOL");
            EnumManifest.AddEnum(enumManifestName, vFloat, "FLOAT");
            EnumManifest.AddEnum(enumManifestName, vString, "STRING");
            EnumManifest.AddEnum(enumManifestName, vStringChooser, "STRINGCHOOSER");
            EnumManifest.AddEnum(enumManifestName, vURL, "URL");
            EnumManifest.AddEnum(enumManifestName, vColor, "COLOR");
            EnumManifest.AddEnum(enumManifestName, vNone, "NONE");
            EnumManifest.AddEnum(enumManifestName, vAll, "ALL");
            EnumManifest.AddEnum(enumManifestName, vAction, "ACTION");
        }
        public static List<string> storeValList
        {
            get
            {
                return (EnumManifest.GetEnumsStoreValDict(enumManifestName).Values.ToList());
            }
        }
    }

    public static class BAVAREnablingRulesetType
    {
        public const int allEnabled = 1;
        public const int allDisabled = 2;
        public const int custom = 3;


        public static string enumManifestName
        {
            get { return "BAVAREnablingRulesetType"; }
        }
        static BAVAREnablingRulesetType()
        {
            EnumManifest.AddEnum(enumManifestName, allEnabled, "All Enabled");
            EnumManifest.AddEnum(enumManifestName, allDisabled, "All Disabled");
            EnumManifest.AddEnum(enumManifestName, custom, "Custom");
        }

    }

    public static class NoneAvailable
    {
        public const int noneAvailable = 1;

        public static string enumManifestName
        {
            get { return "NoneAvailable"; }
        }
        static NoneAvailable()
        {
            EnumManifest.AddEnum(enumManifestName, noneAvailable, "<None Available>");

        }
    }

    public static class FileReferenceCategory
    {
        public const int presetCat = 1;
        public const int legacyPresetCat = 2;
        public const int sceneCat = 3;
        public const int uiapCat = 4;
        public const int addonPackagesFolderCat = 5;
        public const int pluginCat = 6;
        public const int cuaCat = 7;
        public const int clothingCat = 8;

        public static string GetFileTypeFilter(int fileRefCategory)
        {
            if (fileRefCategory == presetCat) return "vap";
            if (fileRefCategory == legacyPresetCat) return "json";
            if (fileRefCategory == sceneCat) return "json";
            if (fileRefCategory == uiapCat) return "uiap";
            if (fileRefCategory == pluginCat) return "cs|cslist|dll";
            if (fileRefCategory == cuaCat) return "assetbundle|scene|unity";
            if (fileRefCategory == clothingCat) return "vam";
            return "";
        }

    }

    public static class ButtonComponentTypes
    {
        public const int targetComponent = 1;
        public const int pluginSettingComponent = 2;
        public const int pluginsLoadComponent = 3;
        public const int appearancePresetComponent = 4;
        public const int clothingComponent = 5;
        public const int vamPlayEditModeComponent = 6;
        public const int skinPresetDecalComponent = 7;
        public const int spawnAtomComponent = 8;
        public const int relativePositionComponent = 9;
        public const int moveAtomComponent = 10;
        public const int motionCaptureComponent = 11;
        public const int worldScaleComponent = 12;
        public const int showVRHandsComponent = 13;
        public const int switchUIAGridComponent = 14;
        public const int decalMakerComponent = 15;
        public const int presetLockComponent = 16;
        public const int hairColorComponent = 17;
        public const int buttonSkinComponent = 18;
        public const int nodeControlOnComponent = 19;
        public const int nodeControlOffComponent = 20;
        public const int nodePhysicsOnComponent = 21;
        public const int nodePhysicsOffComponent = 22;
        public const int nodeSelectionComponent = 23;
        public const int userPreferencesComponent = 24;
        public const int vamTriggerActionComponent = 25;
        public const int morphControlComponent = 26;
        public const int baFilterComponent = 27;
        public const int baVARRulesetComponent = 28;
        

        public const int button = 100;
        public const int operation = 101;
        public const int grid = 102;
        public const int fileRefs = 103;
    }


    public static class FileReferenceTypes
    {
        public const int appearancePreset = BAResourceTypeEnum.presetAppearance;
        public const int animationPreset = BAResourceTypeEnum.presetAnimation;
        public const int clothingPreset = BAResourceTypeEnum.presetClothing;
        public const int posePreset = BAResourceTypeEnum.presetPose;
        public const int hairPreset = BAResourceTypeEnum.presetHair;
        public const int pluginsPreset = BAResourceTypeEnum.presetPlugins;
        public const int morphPreset = BAResourceTypeEnum.presetMorphs;
        public const int skinPreset = BAResourceTypeEnum.presetSkin;
        public const int glutePreset = BAResourceTypeEnum.presetGlutePhysics;
        public const int breastPreset = BAResourceTypeEnum.presetBreastPhys;
        public const int generalPreset = BAResourceTypeEnum.presetGeneral;
        public const int legacyPreset = 50;
        public const int legacyPosePreset = 51;
        public const int legacyLookPreset = 52;
        public const int scene = BAResourceTypeEnum.scene;
        public const int subScene = 53;
        public const int uiap = 54;
        public const int addonPackagesFolder = 55;
        public const int plugin = BAResourceTypeEnum.plugins;
        public const int sessionPluginPreset = 56;
        public const int scenePluginPreset = 57;
        public const int mocap = 58;
        public const int cua = BAResourceTypeEnum.cua;
        public const int femaleClothingItem = BAResourceTypeEnum.femaleClothingItems;
        public const int maleClothingItem = BAResourceTypeEnum.maleClothingItems;

        private static Dictionary<int, int> fileTypeToCategoryDict = new Dictionary<int, int>();

        private static Dictionary<int, string> fileTypeToDefaultFolderDict = new Dictionary<int, string>();
        private static Dictionary<int, string> fileRefTypeDescription = new Dictionary<int, string>();

        public static string enumManifestName
        {
            get { return "FileReferenceTypes"; }
        }
        static FileReferenceTypes()
        {
            InitEnum(enumManifestName, appearancePreset, "appearancePreset",FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Appearance","Appearance Preset");
            InitEnum(enumManifestName, animationPreset, "animationPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\AnimationPresets", "Animation Preset");
            InitEnum(enumManifestName, clothingPreset, "clothingPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Clothing","Clothing Preset");
            InitEnum(enumManifestName, posePreset, "posePreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Pose", "Pose Preset");
            InitEnum(enumManifestName, hairPreset, "hairPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Hair", "Hair Preset");

            InitEnum(enumManifestName, pluginsPreset, "pluginsPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Plugins", "Plugins Preset");
            InitEnum(enumManifestName, morphPreset, "morphPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Morphs", "Morph Preset");
            InitEnum(enumManifestName, skinPreset, "skinPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\Skin", "Skin Preset");
            InitEnum(enumManifestName, glutePreset, "glutePreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\GlutePhysics", "Glute Physics Preset");
            InitEnum(enumManifestName, breastPreset, "breastPreset", FileReferenceCategory.presetCat, "Custom\\Atom\\Person\\BreastPhysics", "Breast Physics Preset");
            InitEnum(enumManifestName, generalPreset, "generalPreset", FileReferenceCategory.presetCat, "Custom\\Atom", "General Preset");
            InitEnum(enumManifestName, legacyPreset, "legacyPreset", FileReferenceCategory.legacyPresetCat, "Saves\\Person\\full", "Legacy Preset");
            InitEnum(enumManifestName, legacyPosePreset, "legacyPosePreset", FileReferenceCategory.legacyPresetCat, "Saves\\Person\\pose","Legacy Pose");
            InitEnum(enumManifestName, legacyLookPreset, "legacyLookPreset", FileReferenceCategory.legacyPresetCat, "Saves\\Person\\appearance","Legacy Look");
            InitEnum(enumManifestName, scene, "scene", FileReferenceCategory.sceneCat, "Saves\\scene","Scene");
            InitEnum(enumManifestName, subScene, "subScene", FileReferenceCategory.sceneCat, "Custom\\SubScene", "SubScene");
            InitEnum(enumManifestName, uiap, "uiap", FileReferenceCategory.uiapCat, UIAConsts._PluginDataSubfolderName, "UIAssist Profile");
            InitEnum(enumManifestName, addonPackagesFolder, "addonPackagesFolder", FileReferenceCategory.addonPackagesFolderCat,"AddonPackages","AddonPackages Folder");
            InitEnum(enumManifestName, plugin, "plugin", FileReferenceCategory.pluginCat,"Custom\\Scripts","Plugin Script");
            InitEnum(enumManifestName, scenePluginPreset, "scenePluginPreset", FileReferenceCategory.presetCat, "Custom\\PluginPresets","Scene Plugin Preset");
            InitEnum(enumManifestName, sessionPluginPreset, "sessionPluginPreset", FileReferenceCategory.presetCat, "Custom\\PluginPresets","Session Plugin Preset");
            InitEnum(enumManifestName, mocap, "mocap", FileReferenceCategory.sceneCat, "Saves\\mocap", "EverLaster Mocap");
            InitEnum(enumManifestName, cua, "cua", FileReferenceCategory.cuaCat, "Custom\\Assets", "Custom Unity Asset");
            InitEnum(enumManifestName, femaleClothingItem, "femaleClothingItem", FileReferenceCategory.clothingCat, "Custom\\Clothing\\Female", "Clothing (Female)");
            InitEnum(enumManifestName, maleClothingItem, "maleClothingItem", FileReferenceCategory.clothingCat, "Custom\\Clothing\\Male", "Clothing (Male)");
        }

        static void InitEnum(string enumName, int enumVal, string storeValLabel, int fileRefCat, string defaultFolder, string description)
        {
            EnumManifest.AddEnum(enumName, enumVal, storeValLabel);
            fileTypeToCategoryDict.Add(enumVal, fileRefCat);
            fileTypeToDefaultFolderDict.Add(enumVal, defaultFolder);
            fileRefTypeDescription.Add(enumVal, description);
        }
        public static string GetFileRefDescription(int fileRefType)
        {
            return fileRefTypeDescription[fileRefType];
        }
        public static int GetFileRefCategory(int fileRefType)
        {
            return fileTypeToCategoryDict[fileRefType];
        }

        public static string GetDefaultFolder(int fileRefType)
        {
            return fileTypeToDefaultFolderDict[fileRefType];
        }

        public static string GetPrefixRemoval(int fileRefType)
        {
            if (fileRefType == scenePluginPreset || fileRefType == sessionPluginPreset) return "Plugins_";
            if (GetFileRefCategory(fileRefType) == FileReferenceCategory.presetCat) return "Preset_";
            
            return "";
        }
    }

    public static class RelativePositionMode
    {
        public const int lastViewedPerson = 1;
        public const int lastViewedFemale = 2;
        public const int lastViewedMale = 3;

        public const int sceneOrigin = 5;
        public const int vrHead = 7;
        public const int vrLeftHand = 8;
        public const int vrRightHand = 9;

        public const int altAtom = 6;

        public static string enumManifestName
        {
            get { return "RelativePositionMode"; }
        }
        static RelativePositionMode()
        {
            InitEnum(enumManifestName, lastViewedPerson, "Last viewed Person");
            InitEnum(enumManifestName, lastViewedFemale, "Last viewed Female");
            InitEnum(enumManifestName, lastViewedMale, "Last viewed Male");

            InitEnum(enumManifestName, sceneOrigin, "Scene Origin");
            InitEnum(enumManifestName, vrHead, "VR Head");
            InitEnum(enumManifestName, vrLeftHand, "VR Left Hand");
            InitEnum(enumManifestName, vrRightHand, "VR Right Hand");
            InitEnum(enumManifestName, altAtom, "2nd Target Atom");
        }

        static void InitEnum(string enumName, int enumVal, string storeValLabel)
        {
            EnumManifest.AddEnum(enumName, enumVal, storeValLabel);
        }
    }

    public static class AtomCategories
    {
        public const int people = 1;
        public const int misc = 2;
        public const int animation = 3;
        public const int force = 4;
        public const int light = 5;
        public const int toys = 6;
        public const int sound = 7;
        public const int triggers = 8;

        public static string enumManifestName
        {
            get { return "AtomCategories"; }
        }
        static AtomCategories()
        {
            InitEnum(enumManifestName, people, "People");
            InitEnum(enumManifestName, misc, "Misc");
            InitEnum(enumManifestName, animation, "Animation");
            InitEnum(enumManifestName, force, "Force");
            InitEnum(enumManifestName, light, "Light");
            InitEnum(enumManifestName, toys, "Toys");
            InitEnum(enumManifestName, sound, "Sound");
            InitEnum(enumManifestName, triggers, "Triggers");

        }

        static void InitEnum(string enumName, int enumVal, string storeValLabel)
        {
            EnumManifest.AddEnum(enumName, enumVal, storeValLabel);
        }

        public static List<string> GetAtomCategories()
        {
            return EnumManifest.GetDisplayValList(enumManifestName);
        }
    }

    public static class AtomTypes
    {
        public const int person = 1;

        public const int cua = 2;
        public const int clothGraphSphere = 3;
        public const int empty = 4;
        public const int imagePanel = 5;
        public const int imagePanelEmissive = 6;
        public const int imagePanelTransparent = 7;
        public const int imagePanelTransparentEmissive = 8;
        public const int simpleSign = 9;
        public const int subScene = 10;
        public const int uiText = 11;
        public const int webBrowser = 12;
        public const int webPanel = 13;
        public const int webPanelEmissive = 14;

        public const int animationPattern = 15;

        public const int cycleForce = 16;
        public const int grabPoint = 17;
        public const int rhythmForce = 18;
        public const int syncForce = 19;

        public const int invisibleLight = 20;
        public const int torch = 21;

        public const int dildo = 22;
        public const int toyAH = 23;
        public const int toyBP = 24;
        public const int paddle = 25;

        public const int aptSpeaker = 26;
        public const int audioSource = 27;
        public const int rhythmAudioSource = 28;

        public const int button = 29;
        public const int collisionTrigger = 30;
        public const int lookAtTrigger = 31;
        public const int uiButton = 32;
        public const int uiSlider = 33;
        public const int uiToggle = 34;
        public const int variableTrigger = 35;

        private static Dictionary<int, List<int>> atomCategoryToTypes = new Dictionary<int, List<int>>();

        public static string enumManifestName
        {
            get { return "AtomTypes"; }
        }
        static AtomTypes()
        {
            InitEnum(enumManifestName, person, "Person",AtomCategories.people);

            InitEnum(enumManifestName, cua, "CustomUnityAsset", AtomCategories.misc);
            InitEnum(enumManifestName, clothGraphSphere, "ClothGrabSphere", AtomCategories.misc);
            InitEnum(enumManifestName, empty, "Empty", AtomCategories.misc);
            InitEnum(enumManifestName, imagePanel, "ImagePanel", AtomCategories.misc);
            InitEnum(enumManifestName, imagePanelEmissive, "ImagePanelEmissive", AtomCategories.misc);
            InitEnum(enumManifestName, imagePanelTransparent, "ImagePanelTransparent", AtomCategories.misc);
            InitEnum(enumManifestName, imagePanelTransparentEmissive, "ImagePanelTransparentEmissive", AtomCategories.misc);
            InitEnum(enumManifestName, simpleSign, "SimpleSign", AtomCategories.misc);
            InitEnum(enumManifestName, subScene, "SubScene", AtomCategories.misc);
            InitEnum(enumManifestName, uiText, "UIText", AtomCategories.misc);
            InitEnum(enumManifestName, webBrowser, "WebBrowser", AtomCategories.misc);
            InitEnum(enumManifestName, webPanel, "WebPanel", AtomCategories.misc);
            InitEnum(enumManifestName, webPanelEmissive, "WebPanelEmissive", AtomCategories.misc);

            InitEnum(enumManifestName, animationPattern, "AnimationPattern", AtomCategories.animation);

            InitEnum(enumManifestName, cycleForce, "CycleForce", AtomCategories.force);
            InitEnum(enumManifestName, grabPoint, "GrabPoint", AtomCategories.force);
            InitEnum(enumManifestName, rhythmForce, "RhythmForce", AtomCategories.force);
            InitEnum(enumManifestName, syncForce, "SyncForce", AtomCategories.force);

            InitEnum(enumManifestName, invisibleLight, "InvisibleLight", AtomCategories.light);
            InitEnum(enumManifestName, torch, "Torch", AtomCategories.light);

            InitEnum(enumManifestName, dildo, "Dildo", AtomCategories.toys);
            InitEnum(enumManifestName, toyAH, "ToyAH", AtomCategories.toys);
            InitEnum(enumManifestName, toyBP, "ToyBP", AtomCategories.toys);
            InitEnum(enumManifestName, paddle, "Paddle", AtomCategories.toys);

            InitEnum(enumManifestName, aptSpeaker, "AptSpeaker", AtomCategories.sound);
            InitEnum(enumManifestName, audioSource, "AudioSource", AtomCategories.sound);
            InitEnum(enumManifestName, rhythmAudioSource, "RhythmAudioSource", AtomCategories.sound);

            InitEnum(enumManifestName, button, "Button", AtomCategories.triggers);
            InitEnum(enumManifestName, collisionTrigger, "CollisionTrigger", AtomCategories.triggers);
            InitEnum(enumManifestName, lookAtTrigger, "LookAtTrigger", AtomCategories.triggers);
            InitEnum(enumManifestName, uiButton, "UIButton", AtomCategories.triggers);
            InitEnum(enumManifestName, uiSlider, "UISlider", AtomCategories.triggers);
            InitEnum(enumManifestName, uiToggle, "UIToggle", AtomCategories.triggers);
            InitEnum(enumManifestName, variableTrigger, "VariableTrigger", AtomCategories.triggers);
        }

        static void InitEnum(string enumName, int enumVal, string storeValLabel, int atomCategory)
        {
            EnumManifest.AddEnum(enumName, enumVal, storeValLabel);
            if (!atomCategoryToTypes.ContainsKey(atomCategory)) atomCategoryToTypes.Add(atomCategory, new List<int>());
            atomCategoryToTypes[atomCategory].Add(enumVal) ;
        }

        public static List<int> GetAtomTypes(int atomCategory =-1)
        {
            if (atomCategory == -1) return EnumManifest.GetEnumsList(enumManifestName);
            else return atomCategoryToTypes[atomCategory];
        }

        public static List<int> GetAtomTypesExcluding(int atomCategoryToExclude)
        {
            List<int> atomTypes = new List<int>();
            foreach (KeyValuePair<int,List<int>> kvp in atomCategoryToTypes)
            {
                if (kvp.Key != atomCategoryToExclude) atomTypes.AddRange(kvp.Value);
            }
            return atomTypes;
        }
    }

    public static class ButtonSize
    {
        public const int micro = 1;
        public const int mini = 2;
        public const int small = 3;
        public const int medium = 4;
        public const int large = 5;
        public static string enumManifestName
        {
            get { return "ButtonSize"; }
        }

        public static class Micro
        {
            public const float width = 30f;
            public const float height = width;
            public static Vector2 dimensions
            {
                get
                {
                    return new Vector2(width, height);
                }
            }
        }

        public static class Mini
        {
            public const float width = 40f;
            public const float height = width;
            public static Vector2 dimensions
            {
                get
                {
                    return new Vector2(width, height);
                }
            }
        }

        public static class Small
        {
            public const float width = 60f;
            public const float height = width;
            public static Vector2 dimensions
            {
                get
                {
                    return new Vector2(width, height);
                }
            }
        }

        public static class Medium
        {
            public const float width = 90f;
            public const float height = width;
            public static Vector2 dimensions
            {
                get
                {
                    return new Vector2(width, height);
                }
            }
        }

        public static class Large
        {
            public const float width = 120f;
            public const float height = width;
            public static Vector2 dimensions
            {
                get
                {
                    return new Vector2(width, height);
                }
            }
        }
        static ButtonSize()
        {
            EnumManifest.AddEnum(enumManifestName, micro, "Micro");
            EnumManifest.AddEnum(enumManifestName, mini, "Mini");
            EnumManifest.AddEnum(enumManifestName, small, "Small");
            EnumManifest.AddEnum(enumManifestName, medium, "Medium");
            EnumManifest.AddEnum(enumManifestName, large, "Large");
        }

        public static string GetLabel(int buttonSize)
        {
            return EnumManifest.GetDisplayVal(enumManifestName, buttonSize);
        }

        public static int GetEnumVal(string buttonSizeLabel)
        {
            return EnumManifest.GetEnumValFromDisplayVal(enumManifestName, buttonSizeLabel);
        }

        public static List<string> displayValsList
        {
            get
            {
                return (EnumManifest.GetDisplayValList(enumManifestName));
            }
        }

        public static void TouchMe() { }
    }

    public static class UIAButtonCategory
    {
        public const int atomControl = 1;
        public const int nodeControl = 2;
        public const int appearance = 3;
        public const int clothing = 4;
        public const int presets = 5;
        public const int legacyPresets = 6;
        public const int pluginSettings = 7;
        public const int pluginControl = 8;
        public const int uiAssist = 9;
        public const int sceneAnim = 10;
        public const int vamUserSettings = 11;
        public const int sceneLoading = 12;
        public const int vrSettings = 13;
        public const int misc = 14;
        public static string enumManifestName
        {
            get { return "UIAButtonCategory"; }
        }

        static UIAButtonCategory()
        {
            EnumManifest.AddEnum(enumManifestName, atomControl, "Atom Control");
            EnumManifest.AddEnum(enumManifestName, nodeControl, "Node Control");
            EnumManifest.AddEnum(enumManifestName, appearance, "Appearance");
            EnumManifest.AddEnum(enumManifestName, clothing, "Clothing");
            EnumManifest.AddEnum(enumManifestName, presets, "Presets");
            EnumManifest.AddEnum(enumManifestName, legacyPresets, "Legacy Presets");
            EnumManifest.AddEnum(enumManifestName, pluginSettings, "Plugin Settings");
            EnumManifest.AddEnum(enumManifestName, pluginControl, "Plugin Control");
            EnumManifest.AddEnum(enumManifestName, uiAssist, "UI Assist");
            EnumManifest.AddEnum(enumManifestName, sceneAnim, "Scene Animation");
            EnumManifest.AddEnum(enumManifestName, sceneLoading, "Scene Loading");
            EnumManifest.AddEnum(enumManifestName, vamUserSettings, "VAM User Settings");           
            EnumManifest.AddEnum(enumManifestName, vrSettings, "VR Settings");
            EnumManifest.AddEnum(enumManifestName, misc, "Miscellaneous");
            
        }

        public static string GetLabel(int buttonCategory)
        {
            return EnumManifest.GetDisplayVal(enumManifestName, buttonCategory);
        }

        public static int GetEnumVal(string buttonCatLabel)
        {
            return EnumManifest.GetEnumValFromDisplayVal(enumManifestName, buttonCatLabel);
        }

        public static List<string> displayValList
        {
            get
            {
                return (EnumManifest.GetDisplayValList(enumManifestName));
            }
        }
    }

    public static class BulkGridSetupButtonTypes
    {
        public static string enumManifestName
        {
            get { return "BulkGridSetupButtonTypes"; }
        }
        static BulkGridSetupButtonTypes()
        {
            EnumManifest.AddEnum(enumManifestName, UIAButtonOpType.loadAppPreset, "Load Appearance Preset");
            EnumManifest.AddEnum(enumManifestName, UIAButtonOpType.loadClothPreset, "Load Clothing Preset");
            EnumManifest.AddEnum(enumManifestName, UIAButtonOpType.loadPosePreset, "Load Pose Preset");
            EnumManifest.AddEnum(enumManifestName, UIAButtonOpType.loadHairPreset, "Load Hair Preset");
        }
    }
    public static class BulkGridSetupTargetTypes
    {
        public static string enumManifestName
        {
            get { return "BulkGridSetupTargetTypes"; }
        }
        static BulkGridSetupTargetTypes()
        {
            EnumManifest.AddEnum(enumManifestName, LastViewedTargetType.lastViewedFemale, "Last viewed Female");
            EnumManifest.AddEnum(enumManifestName, LastViewedTargetType.lastViewedMale, "Last viewed Male");
            EnumManifest.AddEnum(enumManifestName, LastViewedTargetType.lastViewedPerson, "Last viewed Person");
            EnumManifest.AddEnum(enumManifestName, UserChosenTargetType.femaleAtoms, "User chosen Female");
            EnumManifest.AddEnum(enumManifestName, UserChosenTargetType.maleAtoms, "User chosen Male");
            EnumManifest.AddEnum(enumManifestName, UserChosenTargetType.personAtoms, "User chosen Person");
        }
    }


    public static class UIAButtonOpType
    {
        public const int spawnAtom = 1;
        public const int toggleAtomOn = 2;
        public const int hideAtom = 3;
        public const int deleteAtom = 4;
        public const int selectAtom = 5;
        public const int moveAtom = 6;
        public const int teleportAtom = 7;
        public const int toggleAtomCollision = 8;       
        public const int togglePresetLocks = 10;
        public const int changeAtomName = 80;
        public const int parentAtom = 114;
        public const int unParentAtom = 115;
        public const int cloneAtom = 116;
        public const int deleteAtomsExcept = 137;

        public const int detachAtomRoot = 9;
        public const int nodePositionState = 82;
        public const int nodeRotationState = 83;
        public const int toggleNodePositionState = 84;
        public const int toggleNodeRotationState = 85;
        public const int nodePhysics = 86;
        public const int toggleNodePhysics = 87;

        public const int resetScale = 11;
        public const int resetAppearance = 12;
        public const int decalMakerToggle = 13;
        public const int setHairColor = 14;
        public const int suppressScaleLoad = 15;
        public const int suppressClothingLoad = 79;
        public const int onlyLoadClothing = 131;
        public const int setMorphValue = 118;
        public const int adjustMorphValue = 119;
        public const int resetMorphValue = 120;
        public const int zeroMorphValues = 121;
        public const int resetPose = 125;

        public const int removeAllClothing = 16;
        public const int undressAllClothing = 17;
        public const int resetSimAllClothing = 18;
        public const int removeClothingPreset = 19;
        public const int mergeClothingPreset = 20;
        public const int undressClothingPreset = 21;
        public const int resetSimClothingPreset = 22;
        public const int activeClothingEditor = 23;
        public const int lockActiveClothing = 129;
        public const int unlockAllClothing = 130;
        public const int removeClothingByTag = 141;
        public const int wearClothingItem = 152;
        public const int removeClothingItem = 153;
        public const int toggleClothingItem = 154;

        public const int loadAppPreset = 24;
        public const int loadClothPreset = 25;
        public const int loadPosePreset = 26;
        public const int loadHairPreset = 27;
        public const int loadPluginsPreset = 28;
        public const int loadMorphPreset = 29;
        public const int loadSkinPreset = 30;
        public const int loadGlutePreset = 31;
        public const int loadBreastPreset = 32;
        public const int loadGeneralPreset = 33;
        public const int loadAnimationPreset = 109;

        public const int loadLegacyPreset = 34;
        public const int loadLegacyLook = 35;
        public const int loadLegacyPose = 36;
        public const int saveLegacyPreset = 37;
        public const int saveLegacyLook = 38;
        public const int saveLegacyPose = 39;

        public const int pluginAction = 40;
        public const int pluginActionToggle = 41;
        public const int pluginBoolToggle = 42;
        public const int pluginBoolTrue = 43;
        public const int pluginBoolFalse = 44;
        public const int pluginMultiSettings = 45;
        public const int pluginMultiSettingsToggle = 46;
        public const int pluginOpenUI = 105;
        public const int pluginToggleOpenUI = 106;

        public const int loadPlugins = 47;
        public const int unLoadPlugins = 48;
        public const int pluginAssistLoad = 49;
        public const int pluginAssistFind = 50;
        public const int browserAssistOpen = 110;
        public const int browserAssistClose = 111;
        public const int browserAssistToggle = 112;
        public const int browserAssistOpenResourceType = 113;
        public const int browserAssistSetFilters = 124;
        public const int unloadSpecificPlugin = 126;
        public const int baSwitchVARMgmtRuleset = 132;
        public const int baApplyVARMgmtRuleset = 133;

        public const int loadUIAProfile = 51;
        public const int gazeAssistedSelect = 52;
        public const int hideInactiveTargets = 53;
        public const int raiseByHAHeight = 54;
        public const int suppressPresetLocks = 55;
        public const int switchUIAGrid = 56;
        public const int hideUGameControlUI = 88;
        public const int activateGlobalFunction = 127;

        public const int startPlayback = 57;
        public const int stopPlayback = 58;
        public const int resetAnimation = 59;
        public const int toggleLoopPlayback = 60;
        public const int beginRecordMode = 61;
        public const int stopRecording = 62;
        public const int loadMotionCapture = 63;
        public const int loadELMotionCapture = 81;
        public const int toggleMocapPlay = 128;

        public const int freezeMotionSound = 64;
        public const int togglePlayEdit = 65;
        public const int setWorldScale = 66;
        public const int offsetWorldScale = 67;
        public const int teleportPlayer = 68;
        public const int blank = 69;
        public const int triggerVAMAction = 117;
        public const int setPlayMode = 135;
        public const int setEditMode = 136;

        public const int loadScene = 70;
        public const int mergeLoadScene = 71;
        public const int loadSubScene = 72;

        public const int softBodyPhysicsToggle = 73;
        public const int softBodyPhysics = 74;
        public const int desktopVSyncToggle = 75;
        public const int desktopVSync = 76;

        public const int shaderQaulity = 77;
        public const int msaaLevel = 78;
        public const int pixelLightCount = 89;
        public const int smoothPasses = 90;
        public const int glowEffects = 91;
        public const int realtimeReflectionProbesToggle = 92;
        public const int realtimeReflectionProbes = 93;
        public const int physicsRate = 94;
        public const int physicsUpdateCap = 95;
        public const int hqPhysicsToggle = 96;
        public const int hqPhysics = 97;
        public const int perfMon = 98;
        public const int mirrorReflections = 107;
        public const int mirrorReflectionsToggle = 108;
        public const int playerHeightAdjust = 123;
        public const int optimizeMemory = 134;
        public const int lockHeightDuringNavigate = 138;
        public const int freeMoveFollowFloor = 139;
        public const int freeMoveMultiplier = 140;
        public const int toggleTargets = 142;
        public const int hubBrowser = 143;
        public const int mainVAMMenu = 144;
        public const int exitVAM = 145;
        public const int disableAllNav = 146;
        public const int disableGrabNav = 147;
        public const int disableTeleport = 148;
        public const int teleportAllowRot = 149;
        public const int grabNavPosMult = 150;
        public const int grabNavRotMult = 151;

        public const int showHiddenAtoms = 99;
        public const int showVRHands = 100;
        public const int vrHeadCollider = 101;
        public const int renderScale = 102;
        public const int leapMotionEnable = 103;
        public const int leapMotionToggle = 104;
        public const int vrHandCollision = 122;


        // Suppress Clothing Load is using enum val 79
        // Change Atom Name is using enum val 80
        // Load EverLaster MoCp is enum val 81
        // Node contol is enum val 82 to 87
        // GameControlUI Hide is 88
        // Perf settings 89 to 102
        // Leap Motion settings 103 to 104
        // Plugin UI Open 105 to 106
        // Perf Settings Mirror Reflections 107 to 108
        // Load Animation Preset 109
        // BA integrataion 110 to 113
        // Parent Atom 114 to 115
        // Clone Atom 116
        // Trigger VAM Action 117
        // Morphs setting 118 to 121
        // Toggle Hand Collision 122
        // Set Player Height 123
        // Set BAFilters 124
        // Reset Pose 125
        // Remove specific plugin 126
        // Global Function trigger 127
        // Toggle Play/Pause 128
        // Lock Clothing 129-130
        // Only Load Clothing 131
        // BA VAR Mgmt ruleset 132 to 133
        // Optimize Memory 134
        // Set Play/Edit Mode 135-136
        // Delete Atoms Except 137
        // Navigation 138-140
        // Remove Clothing By Tag 141
        // Toggle Targets 142
        // Hub Browser 143
        // Main VAM Menu 144
        // Exit VAM 145
        // Navigation VAM User Prefs 146-151
        // Wear, remove, toogle clothing 152-154


        public static string enumManifestName
        {
            get { return "UIAButtonType"; }
        }

        private static Dictionary<int, int> buttonTypeToCategory;

        private static Dictionary<int, List<int>> buttonTypesToFileReferenceTypes;

        private static Dictionary<int, List<int>> buttonTypesToComponentTypes;

        private static Dictionary<int, int> buttonTypesToMaxStates;

        private static Dictionary<int, string> buttonInactiveLabels;
        private static Dictionary<int, string> buttonActiveLabels;

        public static int GetMaxStates (int buttonType)
        {
            return buttonTypesToMaxStates[buttonType];
        }

        static UIAButtonOpType()
        {
            buttonTypeToCategory = new Dictionary<int, int>();
            buttonTypesToFileReferenceTypes = new Dictionary<int, List<int>>();
            buttonTypesToComponentTypes = new Dictionary<int, List<int>>();
            buttonTypesToMaxStates = new Dictionary<int, int>();
            buttonInactiveLabels = new Dictionary<int, string>();
            buttonActiveLabels = new Dictionary<int, string>();

            AddEnumeration(spawnAtom, UIAButtonCategory.atomControl, "Spawn Atom");
            AddLabel(spawnAtom, "Spawn <ATOMTYPE> at <RELATIVETARGET>");
            AddFileReferenceType(spawnAtom, FileReferenceTypes.appearancePreset);
            AddFileReferenceType(spawnAtom, FileReferenceTypes.posePreset);
            AddFileReferenceType(spawnAtom, FileReferenceTypes.pluginsPreset);
            AddFileReferenceType(spawnAtom, FileReferenceTypes.generalPreset);
            AddFileReferenceType(spawnAtom, FileReferenceTypes.subScene);
            AddFileReferenceType(spawnAtom, FileReferenceTypes.cua);
            AddButtonComponentTypes(spawnAtom, ButtonComponentTypes.spawnAtomComponent,ButtonComponentTypes.relativePositionComponent,ButtonComponentTypes.pluginsLoadComponent,ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(toggleAtomOn, UIAButtonCategory.atomControl, "Toggle Atom On/Off",null,2);
            AddLabel(toggleAtomOn, "Toggle Atom On", "Toggle Atom Off");
            AddButtonComponentTypes(toggleAtomOn, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(hideAtom, UIAButtonCategory.atomControl, "Hide Atom", null, 2);
            AddLabel(hideAtom, "Hide <TARGET>", "Show <TARGET>");
            AddButtonComponentTypes(hideAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(deleteAtom, UIAButtonCategory.atomControl, "Delete Atom");
            AddLabel(deleteAtom, "Delete <TARGET>");
            AddButtonComponentTypes(deleteAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(deleteAtomsExcept, UIAButtonCategory.atomControl, "Delete Atoms Except");
            AddLabel(deleteAtomsExcept, "Delete All Atoms except <TARGET>");
            AddButtonComponentTypes(deleteAtomsExcept, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(selectAtom, UIAButtonCategory.atomControl, "Select Atom");
            AddLabel(selectAtom, "Select <TARGET>");
            AddButtonComponentTypes(selectAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(moveAtom, UIAButtonCategory.atomControl, "Move Atom (VR Only)", null, 2);
            AddLabel(moveAtom, "Move <TARGET>", "Stop Move");
            AddButtonComponentTypes(moveAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.moveAtomComponent,ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(teleportAtom, UIAButtonCategory.atomControl, "Teleport Atom");
            AddLabel(teleportAtom, "Teleport <TARGET> to <RELATIVETARGET>");
            AddButtonComponentTypes(teleportAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.relativePositionComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleAtomCollision, UIAButtonCategory.atomControl, "Toggle Atom Collision", null, 2);
            AddLabel(toggleAtomCollision, "Enable Collision for <TARGET>", "Disable Collision for <TARGET>");
            AddButtonComponentTypes(toggleAtomCollision, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            
            AddEnumeration(togglePresetLocks, UIAButtonCategory.atomControl, "Toggle Preset Locks", null, 2);
            AddLabel(togglePresetLocks, "Activate Preset Locks for '<TARGET>'", "Deactivate Preset Locks for '<TARGET>'");
            AddButtonComponentTypes(togglePresetLocks, ButtonComponentTypes.targetComponent,ButtonComponentTypes.presetLockComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(changeAtomName, UIAButtonCategory.atomControl, "Change Atom Name", null, 1);
            AddLabel(changeAtomName, "Change Atom Name for '<TARGET>'");
            AddButtonComponentTypes(changeAtomName, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(parentAtom, UIAButtonCategory.atomControl, "Parent Atom", null, 1);
            AddLabel(parentAtom, "Parent Atom '<TARGET>'");
            AddButtonComponentTypes(parentAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(unParentAtom, UIAButtonCategory.atomControl, "Unparent Atom", null, 1);
            AddLabel(unParentAtom, "Unparent Atom '<TARGET>'");
            AddButtonComponentTypes(unParentAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(cloneAtom, UIAButtonCategory.atomControl, "Clone Atom", null, 1);
            AddLabel(cloneAtom, "Clone Atom '<TARGET>'");
            AddButtonComponentTypes(cloneAtom, ButtonComponentTypes.targetComponent, ButtonComponentTypes.relativePositionComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(triggerVAMAction, UIAButtonCategory.atomControl, "Trigger VAM Action");
            AddLabel(triggerVAMAction, "Trigger a VAM action");
            AddButtonComponentTypes(triggerVAMAction, ButtonComponentTypes.targetComponent, ButtonComponentTypes.vamTriggerActionComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(detachAtomRoot, UIAButtonCategory.nodeControl, "Detach Root Control", null, 2);
            AddLabel(detachAtomRoot, "Detach Root Control from <TARGET>", "Reattach Root Control to <TARGET>");
            AddButtonComponentTypes(detachAtomRoot, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(nodePositionState, UIAButtonCategory.nodeControl, "Set Position Control States", null, 1);
            AddLabel(nodePositionState, "Set Position Control States for <TARGET>");
            AddButtonComponentTypes(nodePositionState, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodeControlOnComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleNodePositionState, UIAButtonCategory.nodeControl, "Toggle Position Control States", null, 2);
            AddLabel(toggleNodePositionState, "Set Position Control States for <TARGET>", "Unset Position Control States for <TARGET>");
            AddButtonComponentTypes(toggleNodePositionState, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodeControlOnComponent,
                ButtonComponentTypes.nodeControlOffComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(nodeRotationState, UIAButtonCategory.nodeControl, "Set Rotation Control States", null, 1);
            AddLabel(nodeRotationState, "Set Rotation Control States for <TARGET>");
            AddButtonComponentTypes(nodeRotationState, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodeControlOnComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleNodeRotationState, UIAButtonCategory.nodeControl, "Toggle Rotation Control States", null, 2);
            AddLabel(toggleNodeRotationState, "Set Rotation Control States for <TARGET>", "Unset Rotation Control States for <TARGET>");
            AddButtonComponentTypes(toggleNodeRotationState, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodeControlOnComponent, ButtonComponentTypes.nodeControlOffComponent, ButtonComponentTypes.buttonSkinComponent);


            AddEnumeration(nodePhysics, UIAButtonCategory.nodeControl, "Set Node Physics", null, 1);
            AddLabel(nodePhysics, "Set Node Physics for <TARGET>");
            AddButtonComponentTypes(nodePhysics, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodePhysicsOnComponent, ButtonComponentTypes.nodeSelectionComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleNodePhysics, UIAButtonCategory.nodeControl, "Toggle Node Physics", null, 2);
            AddLabel(toggleNodePhysics, "Set Node Physics for <TARGET>", "Unset Node Physics for <TARGET>");
            AddButtonComponentTypes(toggleNodePhysics, ButtonComponentTypes.targetComponent, ButtonComponentTypes.nodePhysicsOnComponent, 
                ButtonComponentTypes.nodePhysicsOffComponent, ButtonComponentTypes.nodeSelectionComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(resetScale, UIAButtonCategory.appearance, "Reset Scale");
            AddLabel(resetScale, "Reset Scale for <TARGET>");
            AddButtonComponentTypes(resetScale, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(resetAppearance, UIAButtonCategory.appearance, "Reset Appearance");
            AddLabel(resetAppearance, "Reset Appearance for <TARGET>");
            AddButtonComponentTypes(resetAppearance, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(decalMakerToggle, UIAButtonCategory.appearance, "Decal Maker Toggle", null, 2);
            AddLabel(decalMakerToggle, "Toggle Decals On for <TARGET>", "Toggle Decals Off for <TARGET>");
            AddButtonComponentTypes(decalMakerToggle, ButtonComponentTypes.targetComponent, ButtonComponentTypes.decalMakerComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(setHairColor, UIAButtonCategory.appearance, "Set Hair Color");
            AddLabel(setHairColor, "Set Hair color for <TARGET>");
            AddButtonComponentTypes(setHairColor, ButtonComponentTypes.targetComponent, ButtonComponentTypes.hairColorComponent, ButtonComponentTypes.buttonSkinComponent);
            if (PatreonFeatures.patreonContentEnabled)
            {
                AddEnumeration(suppressScaleLoad, UIAButtonCategory.appearance, "Suppress Scale Load", null, 2);
                AddLabel(suppressScaleLoad, "Enable Suppress Scale Load", "Disable Suppress Scale Load");
                AddButtonComponentTypes(suppressScaleLoad, ButtonComponentTypes.buttonSkinComponent);
            }
            AddEnumeration(suppressClothingLoad, UIAButtonCategory.appearance, "Suppress Clothing Load", null, 2);
            AddLabel(suppressClothingLoad, "Enable Suppress Clothing Load", "Disable Suppress Clothing Load");
            AddButtonComponentTypes(suppressClothingLoad, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(onlyLoadClothing, UIAButtonCategory.appearance, "Only Load Clothing", null, 2);
            AddLabel(onlyLoadClothing, "Enable Only Load Clothing", "Disable Only Load Clothing");
            AddButtonComponentTypes(onlyLoadClothing, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(setMorphValue, UIAButtonCategory.appearance, "Set Morph Value");
            AddLabel(setMorphValue, "Set Morph Value");
            AddButtonComponentTypes(setMorphValue, ButtonComponentTypes.targetComponent, ButtonComponentTypes.morphControlComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(adjustMorphValue, UIAButtonCategory.appearance, "Adjust Morph Value");
            AddLabel(adjustMorphValue, "Adjust Morph Value");
            AddButtonComponentTypes(adjustMorphValue, ButtonComponentTypes.targetComponent, ButtonComponentTypes.morphControlComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(resetMorphValue, UIAButtonCategory.appearance, "Reset Morph Value");
            AddLabel(resetMorphValue, "Reset Morph Value");
            AddButtonComponentTypes(resetMorphValue, ButtonComponentTypes.targetComponent, ButtonComponentTypes.morphControlComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(zeroMorphValues, UIAButtonCategory.appearance, "Zero Morph Values");
            AddLabel(zeroMorphValues, "Zero Morph Value");
            AddButtonComponentTypes(zeroMorphValues, ButtonComponentTypes.targetComponent, ButtonComponentTypes.morphControlComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(resetPose, UIAButtonCategory.appearance, "Reset Pose");
            AddLabel(resetPose, "Reset Pose for <TARGET>");
            AddButtonComponentTypes(resetPose, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(removeAllClothing, UIAButtonCategory.clothing, "Remove All Clothing");
            AddLabel(removeAllClothing, "Remove all Clothing for <TARGET>");
            AddButtonComponentTypes(removeAllClothing, ButtonComponentTypes.targetComponent,ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(undressAllClothing, UIAButtonCategory.clothing, "Undress All Clothing", null, 2);
            AddLabel(undressAllClothing, "Undress all Clothing for <TARGET>", "Dress All Clothing for <TARGET>");
            AddButtonComponentTypes(undressAllClothing, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);
            
            AddEnumeration(lockActiveClothing, UIAButtonCategory.clothing, "Lock Active Clothing");
            AddLabel(lockActiveClothing, "Lock all Active Clothing");
            AddButtonComponentTypes(lockActiveClothing, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(unlockAllClothing, UIAButtonCategory.clothing, "Unlock All Clothing");
            AddLabel(unlockAllClothing, "Unlock all Clothing");
            AddButtonComponentTypes(unlockAllClothing, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(resetSimAllClothing, UIAButtonCategory.clothing, "Reset Sim All Clothing");
            AddLabel(resetSimAllClothing, "Reset Sim on all Clothing for <TARGET>");
            AddButtonComponentTypes(resetSimAllClothing, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(wearClothingItem, UIAButtonCategory.clothing, "Wear Clothing Item");
            AddLabel(wearClothingItem, "Wear Clothing Item on <TARGET>");
            AddFileReferenceType(wearClothingItem, FileReferenceTypes.femaleClothingItem);
            AddFileReferenceType(wearClothingItem, FileReferenceTypes.maleClothingItem);
            AddButtonComponentTypes(wearClothingItem, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(removeClothingItem, UIAButtonCategory.clothing, "Remove Clothing Item");
            AddLabel(removeClothingItem, "Remove Clothing Item on <TARGET>");
            AddFileReferenceType(removeClothingItem, FileReferenceTypes.femaleClothingItem);
            AddFileReferenceType(removeClothingItem, FileReferenceTypes.maleClothingItem);
            AddButtonComponentTypes(removeClothingItem, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(toggleClothingItem, UIAButtonCategory.clothing, "Toggle Clothing Item", null, 2);
            AddLabel(toggleClothingItem, "Wear Clothing Item on <TARGET>", "Remove Clothing Item on <TARGET>");
            AddFileReferenceType(toggleClothingItem, FileReferenceTypes.femaleClothingItem);
            AddFileReferenceType(toggleClothingItem, FileReferenceTypes.maleClothingItem);
            AddButtonComponentTypes(toggleClothingItem, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

            if (PatreonFeatures.patreonContentEnabled)
            {
                AddEnumeration(removeClothingPreset, UIAButtonCategory.clothing, "Remove Clothing Preset");
                AddLabel(removeClothingPreset, "Remove <FILEREF1> clothing for <TARGET>");
                AddFileReferenceType(removeClothingPreset, FileReferenceTypes.clothingPreset);
                AddButtonComponentTypes(removeClothingPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

                AddEnumeration(mergeClothingPreset, UIAButtonCategory.clothing, "Merge Clothing Preset", null, 2);
                AddLabel(mergeClothingPreset, "Merge <FILEREF1> clothing for <TARGET>", "Unmerge <FILEREF1> clothing for <TARGET>");
                AddFileReferenceType(mergeClothingPreset, FileReferenceTypes.clothingPreset);
                AddButtonComponentTypes(mergeClothingPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

                AddEnumeration(undressClothingPreset, UIAButtonCategory.clothing, "Undress Cloth Preset", "Undress Clothing Preset",2);
                AddLabel(undressClothingPreset, "Undress <FILEREF1> clothing for <TARGET>", "Dress <FILEREF1> clothing for <TARGET>");
                AddFileReferenceType(undressClothingPreset, FileReferenceTypes.clothingPreset);
                AddButtonComponentTypes(undressClothingPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

                AddEnumeration(resetSimClothingPreset, UIAButtonCategory.clothing, "Reset Sim Cloth Preset", "Reset Sim Clothing Preset");
                AddLabel(resetSimClothingPreset, "Sim Reset <FILEREF1> clothing for <TARGET>");
                AddFileReferenceType(resetSimClothingPreset, FileReferenceTypes.clothingPreset);
                AddButtonComponentTypes(resetSimClothingPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);

                AddEnumeration(activeClothingEditor, UIAButtonCategory.clothing, "Active Clothing Editor", null, 2);
                AddLabel(activeClothingEditor, "Open Active Clothing", "Close Active Clothing");
                AddButtonComponentTypes(activeClothingEditor, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);

                AddEnumeration(removeClothingByTag, UIAButtonCategory.clothing, "Remove Clothing By Tag");
                AddLabel(removeClothingByTag, "Remove Clothing By Tag");
                AddButtonComponentTypes(removeClothingByTag, ButtonComponentTypes.targetComponent, ButtonComponentTypes.clothingComponent, ButtonComponentTypes.buttonSkinComponent);
            }

            AddEnumeration(loadAppPreset, UIAButtonCategory.presets, "Load App Preset", "Load Appearance Preset");
            AddLabel(loadAppPreset, "Load Appearance <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadAppPreset, FileReferenceTypes.appearancePreset);
            AddButtonComponentTypes(loadAppPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadAnimationPreset, UIAButtonCategory.presets, "Load Animation Preset", "Load Animation Preset");
            AddLabel(loadAnimationPreset, "Load Animation <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadAnimationPreset, FileReferenceTypes.animationPreset);
            AddButtonComponentTypes(loadAnimationPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadClothPreset, UIAButtonCategory.presets, "Load Clothing Preset");
            AddLabel(loadClothPreset, "Load Clothing <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadClothPreset, FileReferenceTypes.clothingPreset);
            AddButtonComponentTypes(loadClothPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadPosePreset, UIAButtonCategory.presets, "Load Pose Preset");
            AddLabel(loadPosePreset, "Load Pose <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadPosePreset, FileReferenceTypes.posePreset);
            AddButtonComponentTypes(loadPosePreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadHairPreset, UIAButtonCategory.presets, "Load Hair Preset");
            AddLabel(loadHairPreset, "Load Hair <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadHairPreset, FileReferenceTypes.hairPreset);
            AddButtonComponentTypes(loadHairPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadPluginsPreset, UIAButtonCategory.presets, "Load Plugins Preset");
            AddLabel(loadPluginsPreset, "Load Plugins <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadPluginsPreset, FileReferenceTypes.pluginsPreset);
            AddButtonComponentTypes(loadPluginsPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadMorphPreset, UIAButtonCategory.presets, "Load Morph Preset");
            AddLabel(loadMorphPreset, "Load Morph <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadMorphPreset, FileReferenceTypes.morphPreset);
            AddButtonComponentTypes(loadMorphPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadSkinPreset, UIAButtonCategory.presets, "Load Skin Preset");
            AddLabel(loadSkinPreset, "Load Skin <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadSkinPreset, FileReferenceTypes.skinPreset);
            AddButtonComponentTypes(loadSkinPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.skinPresetDecalComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadGlutePreset, UIAButtonCategory.presets, "Load Glute Preset");
            AddLabel(loadGlutePreset, "Load Glute Physics <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadGlutePreset, FileReferenceTypes.glutePreset);
            AddButtonComponentTypes(loadGlutePreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadBreastPreset, UIAButtonCategory.presets, "Load Breast Preset");
            AddLabel(loadBreastPreset, "Load Breast Physics <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadBreastPreset, FileReferenceTypes.breastPreset);
            AddButtonComponentTypes(loadBreastPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadGeneralPreset, UIAButtonCategory.presets, "Load General Preset");
            AddLabel(loadGeneralPreset, "Load General Preset <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadGeneralPreset, FileReferenceTypes.generalPreset);
            AddButtonComponentTypes(loadGeneralPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadLegacyPreset, UIAButtonCategory.legacyPresets, "Load Legacy Preset");
            AddLabel(loadLegacyPreset, "Load Legacy Preset <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadLegacyPreset, FileReferenceTypes.legacyPreset);
            AddButtonComponentTypes(loadLegacyPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadLegacyLook, UIAButtonCategory.legacyPresets, "Load Legacy Appearance", "Load Legacy Look");
            AddLabel(loadLegacyLook, "Load Legacy Look <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadLegacyLook, FileReferenceTypes.legacyLookPreset);
            AddButtonComponentTypes(loadLegacyLook, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadLegacyPose, UIAButtonCategory.legacyPresets, "Load Legacy Pose");
            AddLabel(loadLegacyPose, "Load Legacy Pose <FILEREF1> to <TARGET>");
            AddFileReferenceType(loadLegacyPose, FileReferenceTypes.legacyPosePreset);
            AddButtonComponentTypes(loadLegacyPose, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(saveLegacyPreset, UIAButtonCategory.legacyPresets, "Save Legacy Preset");
            AddLabel(saveLegacyPreset, "Save Legacy Preset <FILEREF1> to <TARGET>");
            AddFileReferenceType(saveLegacyPreset, FileReferenceTypes.legacyPreset);
            AddButtonComponentTypes(saveLegacyPreset, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(saveLegacyLook, UIAButtonCategory.legacyPresets, "Save Legacy Appearance", "Save Legacy Look");
            AddLabel(saveLegacyLook, "Save Legacy Look <FILEREF1> to <TARGET>");
            AddFileReferenceType(saveLegacyLook, FileReferenceTypes.legacyLookPreset);
            AddButtonComponentTypes(saveLegacyLook, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(saveLegacyPose, UIAButtonCategory.legacyPresets, "Save Legacy Pose");
            AddLabel(saveLegacyPose, "Save Legacy Pose <FILEREF1> to <TARGET>");
            AddFileReferenceType(saveLegacyPose, FileReferenceTypes.legacyPosePreset);
            AddButtonComponentTypes(saveLegacyPose, ButtonComponentTypes.targetComponent, ButtonComponentTypes.appearancePresetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginAction, UIAButtonCategory.pluginSettings, "Plugin Action");
            AddLabel(pluginAction, "<PLUGINTYPE>: <PARAMON> for <TARGET>");
            AddButtonComponentTypes(pluginAction, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginActionToggle, UIAButtonCategory.pluginSettings, "Plugin Action Toggle",null,2);
            AddLabel(pluginActionToggle, "<PLUGINTYPE>: <PARAMON> for <TARGET>", "<PLUGINTYPE>: <PARAMOFF> for <TARGET>");
            AddButtonComponentTypes(pluginActionToggle, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginBoolToggle, UIAButtonCategory.pluginSettings, "Plugin Bool Toggle", null, 2);
            AddLabel(pluginBoolToggle, "Set <PLUGINTYPE>: <PARAMON> to TRUE for <TARGET>", "Set <PLUGINTYPE>: <PARAMON> to FALSE for <TARGET>");
            AddButtonComponentTypes(pluginBoolToggle, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginBoolTrue, UIAButtonCategory.pluginSettings, "Set Plugin Bool True");
            AddLabel(pluginBoolTrue, "Set <PLUGINTYPE>: <PARAMON> to TRUE for <TARGET>");
            AddButtonComponentTypes(pluginBoolTrue, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginBoolFalse, UIAButtonCategory.pluginSettings, "Set Plugin Bool False");
            AddLabel(pluginBoolFalse, "Set <PLUGINTYPE>: <PARAMON> to FALSE for <TARGET>");
            AddButtonComponentTypes(pluginBoolFalse, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginMultiSettings, UIAButtonCategory.pluginSettings, "Set Plugin Settings");
            AddLabel(pluginMultiSettings, "<PLUGINTYPE>: Settings for <TARGET>");
            AddButtonComponentTypes(pluginMultiSettings, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginMultiSettingsToggle, UIAButtonCategory.pluginSettings, "Toggle Plugin Settings", null, 2);
            AddLabel(pluginMultiSettingsToggle, "<PLUGINTYPE>: Settings ON for <TARGET>", "<PLUGINTYPE>: Settings OFF for <TARGET>");
            AddButtonComponentTypes(pluginMultiSettingsToggle, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);


            AddEnumeration(pluginOpenUI, UIAButtonCategory.pluginControl, "Plugin Open UI", null, 1);
            AddLabel(pluginOpenUI, "<PLUGINTYPE>: Open Plugin Settings UI");
            AddButtonComponentTypes(pluginOpenUI, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);
/*
            AddEnumeration(pluginToggleOpenUI, UIAButtonCategory.pluginSettings, "Plugin Toggle Open UI", null, 2);
            AddLabel(pluginToggleOpenUI, "<PLUGINTYPE>: Open Plugin Settings UI", "<PLUGINTYPE>: Close Plugin Settings UI");
            AddButtonComponentTypes(pluginToggleOpenUI, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);
*/
            AddEnumeration(loadPlugins, UIAButtonCategory.pluginControl, "Load Plugin(s)");
            AddLabel(loadPlugins, "Load Plugins to <TARGET>");
            AddButtonComponentTypes(loadPlugins, ButtonComponentTypes.targetComponent, ButtonComponentTypes.pluginsLoadComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(unLoadPlugins, UIAButtonCategory.pluginControl, "Unload All Plugins");
            AddLabel(unLoadPlugins, "Unload all Plugins from <TARGET>");
            AddButtonComponentTypes(unLoadPlugins, ButtonComponentTypes.targetComponent,
              ButtonComponentTypes.pluginsLoadComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(unloadSpecificPlugin, UIAButtonCategory.pluginControl, "Unload Specific Plugins");
            AddLabel(unloadSpecificPlugin, "Unload specific Plugin Types from <TARGET>");
            AddButtonComponentTypes(unloadSpecificPlugin, ButtonComponentTypes.targetComponent,
              ButtonComponentTypes.pluginSettingComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(pluginAssistLoad, UIAButtonCategory.pluginControl, "Open PluginAssist Load");
            AddLabel(pluginAssistLoad, "Open PluginAssist Load");
            AddButtonComponentTypes(pluginAssistLoad, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(pluginAssistFind, UIAButtonCategory.pluginControl, "Open PluginAssist Find");
            AddLabel(pluginAssistFind, "Open PluginAssist Find");
            AddButtonComponentTypes(pluginAssistFind, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(browserAssistOpen, UIAButtonCategory.pluginControl, "Open BrowserAssist");
            AddLabel(browserAssistOpen, "Open BrowserAssist");
            AddButtonComponentTypes(browserAssistOpen, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(browserAssistClose, UIAButtonCategory.pluginControl, "Close BrowserAssist");
            AddLabel(browserAssistClose, "Close BrowserAssist");
            AddButtonComponentTypes(browserAssistClose, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(browserAssistToggle, UIAButtonCategory.pluginControl, "Toggle BrowserAssist");
            AddLabel(browserAssistToggle, "Toggle BA Open");
            AddButtonComponentTypes(browserAssistToggle, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(browserAssistOpenResourceType, UIAButtonCategory.pluginControl, "Open BrowserAssist Resource");
            AddLabel(browserAssistOpenResourceType, "Open BrowserAssist Resource");
            AddButtonComponentTypes(browserAssistOpenResourceType, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.pluginsLoadComponent);

            AddEnumeration(browserAssistSetFilters, UIAButtonCategory.pluginControl, "Set BrowserAssist Filters");
            AddLabel(browserAssistSetFilters, "Set BrowserAssist Filters");
            AddButtonComponentTypes(browserAssistSetFilters, ButtonComponentTypes.baFilterComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(baSwitchVARMgmtRuleset, UIAButtonCategory.pluginControl, "Switch BA VAR Enabling Rulesets");
            AddLabel(baSwitchVARMgmtRuleset, "Switch BA VAR Ruleset");
            AddButtonComponentTypes(baSwitchVARMgmtRuleset, ButtonComponentTypes.baVARRulesetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(baApplyVARMgmtRuleset, UIAButtonCategory.pluginControl, "Apply current BA VAR Ruleset");
            AddLabel(baApplyVARMgmtRuleset, "Apply current BA VAR Ruleset");
            AddButtonComponentTypes(baApplyVARMgmtRuleset, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadUIAProfile, UIAButtonCategory.uiAssist, "Load UI Assist Profile");
            AddLabel(loadUIAProfile, "Load UIA Profile <FILEREF1>");
            AddFileReferenceType(loadUIAProfile, FileReferenceTypes.uiap);
            AddButtonComponentTypes(loadUIAProfile, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(gazeAssistedSelect, UIAButtonCategory.uiAssist, "Gaze Assisted Select",null,2);
            AddLabel(gazeAssistedSelect, "Gaze Assisted Select ON", "Gaze Assisted Select OFF");
            AddButtonComponentTypes(gazeAssistedSelect, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(hideInactiveTargets, UIAButtonCategory.vamUserSettings, "Hide Inactive Targets", null, 2);
            AddLabel(hideInactiveTargets, "Hide Inactive Targets", "Show Inactive Targets");
            AddButtonComponentTypes(hideInactiveTargets, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(raiseByHAHeight, UIAButtonCategory.uiAssist, "Raise People by Heel Adjust Height", null, 2);
            AddLabel(raiseByHAHeight, "Enable Heel Adjust Height raise", "Disable Heel Adjust Height raise");
            AddButtonComponentTypes(raiseByHAHeight, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(suppressPresetLocks, UIAButtonCategory.uiAssist, "Suppress Preset Locks on UIA Preset Loads", null, 2);
            AddLabel(suppressPresetLocks, "Suppress Preset Locks", "Unsuppress Preset Locks");
            AddButtonComponentTypes(suppressPresetLocks, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(switchUIAGrid, UIAButtonCategory.uiAssist, "Switch UIA Screen","Switch UIA Grid");
            AddLabel(switchUIAGrid, "Switch to Grid <UIASCREEN>");
            AddButtonComponentTypes(switchUIAGrid,ButtonComponentTypes.switchUIAGridComponent , ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(hideUGameControlUI, UIAButtonCategory.uiAssist, "Hide Game Control UI", "Hide Game Control UI");
            AddLabel(hideUGameControlUI, "Hide Game Control UI");
            AddButtonComponentTypes(hideUGameControlUI, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(activateGlobalFunction, UIAButtonCategory.uiAssist, "Activate Global Function");
            AddLabel(activateGlobalFunction, "Activate Global Function");
            AddButtonComponentTypes(activateGlobalFunction, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(startPlayback, UIAButtonCategory.sceneAnim, "Start Playback");
            AddLabel(startPlayback, "Play Scene Mocap Animation");
            AddButtonComponentTypes(startPlayback, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(stopPlayback, UIAButtonCategory.sceneAnim, "Stop Playback");
            AddLabel(stopPlayback, "Stop Scene Mocap Animation");
            AddButtonComponentTypes(stopPlayback, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleMocapPlay, UIAButtonCategory.sceneAnim, "Toggle Mocap Play",null,2);
            AddLabel(toggleMocapPlay,"Start Scene Mocap Animation", "Stop Scene Mocap Animation");
            AddButtonComponentTypes(toggleMocapPlay, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(resetAnimation, UIAButtonCategory.sceneAnim, "Reset Animation");
            AddLabel(resetAnimation, "Reset Scene Mocap Animation");
            AddButtonComponentTypes(resetAnimation, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(toggleLoopPlayback, UIAButtonCategory.sceneAnim, "Toggle Loop Playback",null,2);
            AddLabel(toggleLoopPlayback, "Enable Scene Mocap Loop", "Disable Scene Mocap Loop");
            AddButtonComponentTypes(toggleLoopPlayback, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(beginRecordMode, UIAButtonCategory.sceneAnim, "Begin Record Mode");
            AddLabel(beginRecordMode, "Begin Scene Mocap Record");
            AddButtonComponentTypes(beginRecordMode, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(stopRecording, UIAButtonCategory.sceneAnim, "Stop Recording");
            AddLabel(stopRecording, "Stop Scene Mocap Record");
            AddButtonComponentTypes(stopRecording, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(loadMotionCapture, UIAButtonCategory.sceneAnim, "Load Motion Capture from Scene");
            AddLabel(loadMotionCapture, "Load Mocap from <FILEREF1>");
            AddFileReferenceType(loadMotionCapture, FileReferenceTypes.scene);
            AddButtonComponentTypes(loadMotionCapture, ButtonComponentTypes.targetComponent, ButtonComponentTypes.motionCaptureComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(loadELMotionCapture, UIAButtonCategory.sceneAnim, "Load EverLaster Mocap");
            AddLabel(loadELMotionCapture, "Load Mocap from <FILEREF1>");
            AddFileReferenceType(loadELMotionCapture, FileReferenceTypes.mocap);
            AddButtonComponentTypes(loadELMotionCapture, ButtonComponentTypes.targetComponent, ButtonComponentTypes.motionCaptureComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(freezeMotionSound, UIAButtonCategory.misc, "Freeze Motion/Sound",null,2);
            AddLabel(freezeMotionSound, "Freeze Motion / Sound", "Unfreeze Motion / Sound");
            AddButtonComponentTypes(freezeMotionSound, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(togglePlayEdit, UIAButtonCategory.misc, "Toggle Play/Edit Mode",null,2);
            AddLabel(togglePlayEdit, "Edit Mode", "Play Mode");
            AddButtonComponentTypes(togglePlayEdit, ButtonComponentTypes.vamPlayEditModeComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(setEditMode, UIAButtonCategory.misc, "Set Edit Mode", null, 1);
            AddLabel(setEditMode, "Set Edit Mode");
            AddButtonComponentTypes(setEditMode, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.vamPlayEditModeComponent);
            AddEnumeration(setPlayMode, UIAButtonCategory.misc, "Set Play Mode", null, 1);
            AddLabel(setPlayMode, "Set Play Mode");
            AddButtonComponentTypes(setPlayMode, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.vamPlayEditModeComponent);
            AddEnumeration(setWorldScale, UIAButtonCategory.misc, "Set World Scale");
            AddLabel(setWorldScale, "Set World Scale to <WORLDSCALE>");
            AddButtonComponentTypes(setWorldScale, ButtonComponentTypes.worldScaleComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(offsetWorldScale, UIAButtonCategory.misc, "Offset World Scale");
            AddButtonComponentTypes(offsetWorldScale, ButtonComponentTypes.worldScaleComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(teleportPlayer, UIAButtonCategory.misc, "Teleport Player");
            AddLabel(teleportPlayer, "Teleport Player to <RELATIVETARGET>");
            AddButtonComponentTypes(teleportPlayer, ButtonComponentTypes.relativePositionComponent, ButtonComponentTypes.buttonSkinComponent);
            AddEnumeration(blank, UIAButtonCategory.misc, "Blank");
            AddLabel(blank, "");           

            AddEnumeration(loadScene, UIAButtonCategory.sceneLoading, "Load Scene");
            AddLabel(loadScene, "Load Scene <FILEREF1>");
            AddFileReferenceType(loadScene, FileReferenceTypes.scene);
            AddFileReferenceType(loadScene, FileReferenceTypes.addonPackagesFolder);
            AddButtonComponentTypes(loadScene, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(mergeLoadScene, UIAButtonCategory.sceneLoading, "Merge Load Scene");
            AddLabel(mergeLoadScene, "Merge Load Scene <FILEREF1>");
            AddFileReferenceType(mergeLoadScene, FileReferenceTypes.scene);
            AddFileReferenceType(mergeLoadScene, FileReferenceTypes.addonPackagesFolder);
            AddButtonComponentTypes(mergeLoadScene, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(loadSubScene, UIAButtonCategory.sceneLoading, "Load SubScene");
            AddLabel(loadSubScene, "Load SubScene <FILEREF1>");
            AddFileReferenceType(loadSubScene, FileReferenceTypes.subScene);
            AddButtonComponentTypes(loadSubScene, ButtonComponentTypes.targetComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(softBodyPhysicsToggle, UIAButtonCategory.vamUserSettings, "Toggle Soft Body Physics",null,2);
            AddLabel(softBodyPhysicsToggle, "Enable Soft Body Physics", "Disable Soft Body Physics");
            AddButtonComponentTypes(softBodyPhysicsToggle, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(softBodyPhysics, UIAButtonCategory.vamUserSettings, "Set Soft Body Physics", null, 1);
            AddLabel(softBodyPhysics, "Set Soft Body Physics");
            AddButtonComponentTypes(softBodyPhysics, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(desktopVSyncToggle, UIAButtonCategory.vamUserSettings, "Toggle Desktop VSync", null, 2);
            AddLabel(desktopVSyncToggle, "Enable Desktop VSync", "Disable Desktop VSync");
            AddButtonComponentTypes(desktopVSyncToggle, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(desktopVSync, UIAButtonCategory.vamUserSettings, "Set Desktop VSync", null, 1);
            AddLabel(desktopVSync, "Set Desktop VSync");
            AddButtonComponentTypes(desktopVSync, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(perfMon, UIAButtonCategory.vamUserSettings, "Toggle Performance Monitor", null, 2);
            AddLabel(perfMon, "Enable Perf Monitor", "Disable Perf Monitor");
            AddButtonComponentTypes(perfMon, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(showHiddenAtoms, UIAButtonCategory.vamUserSettings, "Toggle Show Hidden Atoms", null, 2);
            AddLabel(showHiddenAtoms, "Show Hidden Atoms", "Disable Show Hidden Atoms");
            AddButtonComponentTypes(showHiddenAtoms, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(showVRHands, UIAButtonCategory.vrSettings, "Toggle Show VR Hands", null, 2);
            AddLabel(showVRHands, "Show VR Hands", "Hide VR Hands");
            AddButtonComponentTypes(showVRHands, ButtonComponentTypes.showVRHandsComponent, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(vrHeadCollider, UIAButtonCategory.vrSettings, "Toggle VR Head Collider", null, 2);
            AddLabel(vrHeadCollider, "Enable VR Head Collider", "Disable VR Head Collider");
            AddButtonComponentTypes(vrHeadCollider, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(shaderQaulity, UIAButtonCategory.vamUserSettings, "Set Shader Quality", null, 1);
            AddLabel(shaderQaulity, "Set Shader Quality");
            AddButtonComponentTypes(shaderQaulity, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(msaaLevel, UIAButtonCategory.vamUserSettings, "Set MSAA Level", null, 1);
            AddLabel(msaaLevel, "Set MSAA Level");
            AddButtonComponentTypes(msaaLevel, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(pixelLightCount, UIAButtonCategory.vamUserSettings, "Set Pixel Light Count", null, 1);
            AddLabel(pixelLightCount, "Set Pixel Light Count");
            AddButtonComponentTypes(pixelLightCount, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(smoothPasses, UIAButtonCategory.vamUserSettings, "Set Smooth Passes", null, 1);
            AddLabel(smoothPasses, "Set Smooth Passes");
            AddButtonComponentTypes(smoothPasses, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(glowEffects, UIAButtonCategory.vamUserSettings, "Set Glow Effects", null, 1);
            AddLabel(glowEffects, "Set Glow EFfects");
            AddButtonComponentTypes(glowEffects, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(realtimeReflectionProbesToggle, UIAButtonCategory.vamUserSettings, "Toggle RealTime Reflection Probes", null, 2);
            AddLabel(realtimeReflectionProbesToggle, "Set RealTime Reflection Probes", "Unset RealTime Reflection Probes");
            AddButtonComponentTypes(realtimeReflectionProbesToggle, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(realtimeReflectionProbes, UIAButtonCategory.vamUserSettings, "Set RealTime Reflection Probes", null, 1);
            AddLabel(realtimeReflectionProbes, "Set RealTime Reflection Probes");
            AddButtonComponentTypes(realtimeReflectionProbes, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(physicsRate, UIAButtonCategory.vamUserSettings, "Set Physics Rate", null, 1);
            AddLabel(physicsRate, "Set Physics Rate");
            AddButtonComponentTypes(physicsRate, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(physicsUpdateCap, UIAButtonCategory.vamUserSettings, "Set Physics Update Cap", null, 1);
            AddLabel(physicsUpdateCap, "Set Physics Update Cap");
            AddButtonComponentTypes(physicsUpdateCap, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(hqPhysicsToggle, UIAButtonCategory.vamUserSettings, "Toggle High Quality Physics", null, 2);
            AddLabel(hqPhysicsToggle, "Set High Quality Physics", "Unset High Quality Physics");
            AddButtonComponentTypes(hqPhysicsToggle, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(hqPhysics, UIAButtonCategory.vamUserSettings, "Set High Quality Physics", null, 1);
            AddLabel(hqPhysics, "Set High Quality Physics");
            AddButtonComponentTypes(hqPhysics, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(mirrorReflectionsToggle, UIAButtonCategory.vamUserSettings, "Toggle Mirror Reflections", null, 2);
            AddLabel(mirrorReflectionsToggle, "Enable Mirror Reflections", "Disable Mirror Reflections");
            AddButtonComponentTypes(mirrorReflectionsToggle, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(mirrorReflections, UIAButtonCategory.vamUserSettings, "Set Mirror Reflections", null, 1);
            AddLabel(mirrorReflections, "Set Mirror Reflections");
            AddButtonComponentTypes(mirrorReflections, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(playerHeightAdjust, UIAButtonCategory.vamUserSettings, "Set Player Height Adjust", null, 1);
            AddLabel(playerHeightAdjust, "Set Player Height Adjust");
            AddButtonComponentTypes(playerHeightAdjust, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(optimizeMemory, UIAButtonCategory.vamUserSettings, "Optimize Memory", null, 1);
            AddLabel(optimizeMemory, "Optimize Memory");
            AddButtonComponentTypes(optimizeMemory, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(lockHeightDuringNavigate, UIAButtonCategory.vamUserSettings, "Navigate Lock Height", null, 1);
            AddLabel(lockHeightDuringNavigate, "Navigate Lock Height");
            AddButtonComponentTypes(lockHeightDuringNavigate, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(freeMoveFollowFloor, UIAButtonCategory.vamUserSettings, "Free Move Follow Floor", null, 1);
            AddLabel(freeMoveFollowFloor, "Free Move Follow Floor");
            AddButtonComponentTypes(freeMoveFollowFloor, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(freeMoveMultiplier, UIAButtonCategory.vamUserSettings, "Set Free Nav Multiplier", null, 1);
            AddLabel(freeMoveMultiplier, "Free Nav Multiplier");
            AddButtonComponentTypes(freeMoveMultiplier, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(disableAllNav, UIAButtonCategory.vamUserSettings, "Disable All Navigation", null, 1);
            AddLabel(disableAllNav, "Disable All Navigation");
            AddButtonComponentTypes(disableAllNav, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(disableGrabNav, UIAButtonCategory.vamUserSettings, "Disable Grab Navigation", null, 1);
            AddLabel(disableGrabNav, "Disable Grab Navigation");
            AddButtonComponentTypes(disableGrabNav, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(disableTeleport, UIAButtonCategory.vamUserSettings, "Disable Teleport", null, 1);
            AddLabel(disableTeleport, "Disable Teleport");
            AddButtonComponentTypes(disableTeleport, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(teleportAllowRot, UIAButtonCategory.vamUserSettings, "Teleport Allow Rotation", null, 1);
            AddLabel(teleportAllowRot, "Teleport Allow Rotation");
            AddButtonComponentTypes(teleportAllowRot, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(grabNavPosMult, UIAButtonCategory.vamUserSettings, "Grab Nav Position Mult", null, 1);
            AddLabel(grabNavPosMult, "Grab Nav Position Mult");
            AddButtonComponentTypes(grabNavPosMult, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(grabNavRotMult, UIAButtonCategory.vamUserSettings, "Grab Nav Rotation Mult", null, 1);
            AddLabel(grabNavRotMult, "Grab Nav Rotation Mult");
            AddButtonComponentTypes(grabNavRotMult, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(renderScale, UIAButtonCategory.vamUserSettings, "Set Render Scale", null, 1);
            AddLabel(renderScale, "Set Render Scale");
            AddButtonComponentTypes(renderScale, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.userPreferencesComponent);

            AddEnumeration(leapMotionEnable, UIAButtonCategory.vrSettings, "Enable/Disable Leap Motion", null, 1);
            AddLabel(leapMotionEnable, "Enable/Disable Leap Motion");
            AddButtonComponentTypes(leapMotionEnable, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.showVRHandsComponent);

            AddEnumeration(leapMotionToggle, UIAButtonCategory.vrSettings, "Toggle Leap Motion", null, 2);
            AddLabel(leapMotionToggle, "Enable Leap Motion", "Disable Leap Motion");
            AddButtonComponentTypes(leapMotionToggle, ButtonComponentTypes.buttonSkinComponent, ButtonComponentTypes.showVRHandsComponent);

            AddEnumeration(vrHandCollision, UIAButtonCategory.vrSettings, "Toggle VR Hand Collision", null, 2);
            AddLabel(vrHandCollision, "Enable VR Hand Collision", "Disable VR Hand Collision");
            AddButtonComponentTypes(vrHandCollision, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(toggleTargets, UIAButtonCategory.vamUserSettings, "Toggle VAM Target Visibility", null, 1);
            AddLabel(toggleTargets, "Toggle VAM Target Visibility");
            AddButtonComponentTypes(toggleTargets, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(hubBrowser, UIAButtonCategory.vamUserSettings, "Open Hub Browser", null, 1);
            AddLabel(hubBrowser, "Open Hub Browser");
            AddButtonComponentTypes(hubBrowser, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(mainVAMMenu, UIAButtonCategory.vamUserSettings, "Open Main VAM Menu", null, 1);
            AddLabel(mainVAMMenu, "Open Main VAM Menu");
            AddButtonComponentTypes(mainVAMMenu, ButtonComponentTypes.buttonSkinComponent);

            AddEnumeration(exitVAM, UIAButtonCategory.vamUserSettings, "Exit VAM", null, 1);
            AddLabel(exitVAM, "Exit VAM");
            AddButtonComponentTypes(exitVAM, ButtonComponentTypes.buttonSkinComponent);
        }

        private static void AddEnumeration(int enumeration, int buttonCat, string storeValLabel, string altLabel = null, int maxStates=1)
        {
            EnumManifest.AddEnum(enumManifestName, enumeration, storeValLabel, altLabel);
            buttonTypeToCategory.Add(enumeration, buttonCat);
            buttonTypesToMaxStates.Add(enumeration, maxStates);
        }
        private static void AddFileReferenceType(int enumeration, int fileRefType)
        {
            if (!buttonTypesToFileReferenceTypes.ContainsKey(enumeration)) buttonTypesToFileReferenceTypes.Add(enumeration, new List<int>());
            if (!buttonTypesToFileReferenceTypes[enumeration].Contains(fileRefType)) buttonTypesToFileReferenceTypes[enumeration].Add(fileRefType);
        }

        private static void AddButtonComponentTypes(int enumeration, params int[] componentTypes)
        {
            if (!buttonTypesToComponentTypes.ContainsKey(enumeration)) buttonTypesToComponentTypes.Add(enumeration, new List<int>());
            foreach (int componentType in componentTypes)
            {
                buttonTypesToComponentTypes[enumeration].Add(componentType);
            }
        }

        private static void AddLabel(int enumeration, string inactiveLabel, string activeLabel = "")
        {
            if (buttonInactiveLabels.ContainsKey(enumeration)) SuperController.LogError("UIAssist: duplicate button labels registered for button type " + enumeration.ToString()) ;
            buttonInactiveLabels.Add(enumeration, inactiveLabel);
            if (buttonTypesToMaxStates[enumeration] > 1)
            {
                if (activeLabel != "") buttonActiveLabels.Add(enumeration, activeLabel);
                else SuperController.LogError("UIAssist: No Active label set for button type " + enumeration.ToString());
            }
            
        }

        public static string GetLabel(int buttonType)
        {
            return EnumManifest.GetDisplayVal(enumManifestName, buttonType);
        }
        public static int GetEnumVal(string buttonTypeLabel)
        {
            return EnumManifest.GetEnumValFromDisplayVal(enumManifestName, buttonTypeLabel);
        }
        public static List<string> displayValsList
        {
            get
            {
                return (EnumManifest.GetDisplayValList(enumManifestName));
            }
        }

        public static int GetButtonCategory(int buttonType)
        {
            if (!buttonTypeToCategory.ContainsKey(buttonType)) SuperController.LogError("UIAssist: Invalid enumeration in UIAButtonType.GetButtonCategory - " + buttonType.ToString());
            return buttonTypeToCategory[buttonType];
        }

        public static List<string> GetButtonTypeList(int buttonCat)
        {
            List<string> buttonTypes = new List<string>();
            foreach (KeyValuePair<int, int> kvp in buttonTypeToCategory)
            {
                if (kvp.Value == buttonCat) buttonTypes.Add(EnumManifest.GetDisplayVal(UIAButtonOpType.enumManifestName, kvp.Key));
            }

            return buttonTypes;
        }

        public static string GetInactiveLabel(int _buttonType)
        {
            if (!buttonInactiveLabels.ContainsKey(_buttonType)) SuperController.LogError("UIA.UIAButtonType.GetInactiveLabel: Missing inactive label for button type"+_buttonType.ToString());
            return buttonInactiveLabels[_buttonType];
        }
        public static string GetActiveLabel(int _buttonType)
        {
            if (buttonTypesToMaxStates[_buttonType] < 2) return GetInactiveLabel(_buttonType);
            if (!buttonActiveLabels.ContainsKey(_buttonType)) SuperController.LogError("UIA.UIAButtonType.GetActiveLabel: Missing active label for button type" + _buttonType.ToString());
            return buttonActiveLabels[_buttonType];
        }

        public static List<int> GetButtonTypeExclusions(int buttonCatInclusion)
        {
            List<int> exclusionList = new List<int>();
            foreach (KeyValuePair<int, int> kvp in buttonTypeToCategory)
            {
                if (kvp.Value != buttonCatInclusion) exclusionList.Add(kvp.Key);
            }

            return exclusionList;
        }

        public static List<int> GetFileReferenceTypes(int _buttonType)
        {
            List<int> fileRefTypes = new List<int>();
            if (buttonTypesToFileReferenceTypes.ContainsKey(_buttonType)) return buttonTypesToFileReferenceTypes[_buttonType];
            return fileRefTypes;
        }

        public static bool IsLegacyPresetLoadSaveType(int _buttonType)
        {
            return (GetButtonCategory(_buttonType) == UIAButtonCategory.legacyPresets);
        }
        public static bool IsLegacyPresetSaveType(int _buttonType)
        {
            return (_buttonType == saveLegacyPreset || _buttonType == saveLegacyLook || _buttonType == saveLegacyPose);
        }
        public static bool IsNonLegacyPresetLoadType(int _buttonType)
        {
            return GetButtonCategory(_buttonType) == UIAButtonCategory.presets;
        }

        public static bool IsClothingPresetType(int _buttonType)
        {
            return _buttonType == removeClothingPreset || _buttonType == mergeClothingPreset || _buttonType == undressClothingPreset || _buttonType == resetSimClothingPreset;
        }

        public static bool IsClothingItemType(int _buttonType)
        {
            return _buttonType == removeClothingItem || _buttonType == wearClothingItem || _buttonType == toggleClothingItem ;
        }

        public static bool IsPresetType(int _buttonType)
        {
            return IsLegacyPresetLoadSaveType(_buttonType) || IsNonLegacyPresetLoadType(_buttonType) || IsClothingPresetType(_buttonType);
        }

        public static bool IsNonPersonAtomTargetableType(int _buttonType)
        {
            return _buttonType==toggleAtomOn || _buttonType == hideAtom || _buttonType == deleteAtom || _buttonType == deleteAtomsExcept || _buttonType == selectAtom || _buttonType == loadSubScene || _buttonType == moveAtom || _buttonType == teleportAtom || _buttonType == toggleAtomCollision || _buttonType==loadGeneralPreset ||GetButtonCategory(_buttonType)== UIAButtonCategory.pluginSettings || GetButtonCategory(_buttonType) == UIAButtonCategory.pluginControl || _buttonType==changeAtomName || _buttonType == parentAtom || _buttonType == unParentAtom || _buttonType == cloneAtom || _buttonType == triggerVAMAction;
        }

        public static bool IsClothingPresetLoadType(int _buttonType)
        {
            return (_buttonType == removeClothingPreset || _buttonType == mergeClothingPreset || _buttonType == undressClothingPreset || _buttonType == resetSimClothingPreset || _buttonType == loadClothPreset);
        }

        public static bool IsUIAClothingPresetLoadType(int _buttonType)
        {
            return (_buttonType == removeClothingPreset || _buttonType == mergeClothingPreset || _buttonType == undressClothingPreset || _buttonType == resetSimClothingPreset);
        }

        public static bool IsSceneLoadType(int _buttonType)
        {
            return _buttonType == loadScene || _buttonType == loadMotionCapture || _buttonType == mergeLoadScene;
        }
        public static bool IsUIAPLoadType(int _buttonType)
        {
            return _buttonType == loadUIAProfile;
        }

        //Button is of a toggle type (e.g. 2 states) and uses a preset file
        public static bool IsPresetToggleType(int _buttonType)
        {
            return _buttonType == undressClothingPreset || _buttonType == mergeClothingPreset || _buttonType == undressClothingPreset;

        }

        public static bool IsAtomTargetable(int _buttonType)
        {
            return ((_buttonType != suppressScaleLoad  &&
                GetButtonCategory(_buttonType) != UIAButtonCategory.misc &&
                GetButtonCategory(_buttonType) != UIAButtonCategory.uiAssist &&
                GetButtonCategory(_buttonType) != UIAButtonCategory.sceneAnim &&
                _buttonType != pluginAssistLoad &&
                _buttonType != pluginAssistFind &&
                _buttonType != browserAssistOpen &&
                _buttonType != browserAssistClose &&
                _buttonType != browserAssistToggle &&
                _buttonType != browserAssistOpenResourceType) ||
                _buttonType == loadMotionCapture ||
                _buttonType == loadELMotionCapture ||
                _buttonType == triggerVAMAction);

        }

        public static bool IsOnlyPersonAtomTargetable(int _buttonType)
        {
            return (IsAtomTargetable(_buttonType) && !IsNonPersonAtomTargetableType(_buttonType));
        }

        public static string GetLegacyUIAPFileStoreNumber(int _buttonType, int fileRefType)
        {
            string fileStoreNumber = "1";
            if (fileRefType == FileReferenceTypes.addonPackagesFolder) fileStoreNumber = "2";
            if (_buttonType == spawnAtom && fileRefType == FileReferenceTypes.posePreset) fileStoreNumber = "3";
            if (_buttonType == spawnAtom && fileRefType == FileReferenceTypes.pluginsPreset) fileStoreNumber = "-1";
            return (fileStoreNumber);
        }
        public static int GetFileRefTypeFromLegacyUIAPFileStoreNumber(int _buttonType, int legacyFileRef,int spawnAtomType=-1)
        {
            if (!buttonTypesToFileReferenceTypes.ContainsKey(_buttonType)) return -1;

            if ((_buttonType == loadScene || _buttonType == mergeLoadScene) && legacyFileRef==2) return(FileReferenceTypes.addonPackagesFolder);

            if (_buttonType == spawnAtom)
            {
                if (legacyFileRef == 3) return FileReferenceTypes.posePreset;
                if (legacyFileRef == 1)
                {
                    if (spawnAtomType == AtomTypes.person) return FileReferenceTypes.appearancePreset;
                    else if (spawnAtomType == AtomTypes.subScene) return FileReferenceTypes.subScene;
                    else return FileReferenceTypes.generalPreset;
                }
            }

            return buttonTypesToFileReferenceTypes[_buttonType].First();
        }

        public static bool IsComponentInButtonType(int buttonType, int componentType)
        {
            if (!buttonTypesToComponentTypes.ContainsKey(buttonType)) return false;
            return (buttonTypesToComponentTypes[buttonType].Contains(componentType));
        }

        public static List<int> GetComponentTypes(int buttonType)
        {
            if (!buttonTypesToComponentTypes.ContainsKey(buttonType)) return new List<int>();
            return (buttonTypesToComponentTypes[buttonType]);
        }
    }



    public static class TargetCategory
    {
        public const int gazeSelectedAtom = 1;
        public const int vamSelectedAtom = 2;
        public const int atomGroup = 3;
        public const int specificAtom = 4;
        public const int userChosenAtom = 5;
        public const int scenePlugins = 6;
        public const int sessionPlugins = 7;
        public const int triggerAtom = 8;

        public static string enumManifestName
        {
            get { return "TargetCategory"; }
        }

        static TargetCategory()
        {
            EnumManifest.AddEnum(enumManifestName, gazeSelectedAtom, "Gaze Selected Atom");
            EnumManifest.AddEnum(enumManifestName, vamSelectedAtom, "VAM Selected Atom");
            EnumManifest.AddEnum(enumManifestName, atomGroup, "Atom Group");
            EnumManifest.AddEnum(enumManifestName, specificAtom, "Specific Atom");
            EnumManifest.AddEnum(enumManifestName, userChosenAtom, "User Chosen Atom");
            EnumManifest.AddEnum(enumManifestName, scenePlugins, "Scene Plugins");
            EnumManifest.AddEnum(enumManifestName, sessionPlugins, "Session Plugins");
            EnumManifest.AddEnum(enumManifestName, triggerAtom, "Trigger Atom");
        }

        public static string GetLabel(int targetCategory)
        {
            return EnumManifest.GetDisplayVal(enumManifestName, targetCategory);
        }

        public static int GetEnumVal(string buttonCatLabel)
        {
            return EnumManifest.GetEnumValFromDisplayVal(enumManifestName, buttonCatLabel);
        }

        public static List<string> displayValList
        {
            get
            {
                return (EnumManifest.GetDisplayValList(enumManifestName));
            }
        }
    }

    public static class FileSelectionMode
    {
        public const int singleFile = 1;
        public const int randomFromFolder = 2;
        public const int alphabeticalFromFolder = 3;
        public const int chooseFromFolder = 4;
        public const int randomFromBA = 5;
        public const int sequentialFromBA = 6;
        public const int chooseFromBA = 7;
        public const int none = 8;

        public static string enumManifestName
        {
            get { return "FileSelectionMode"; }
        }

        static FileSelectionMode()
        {
            EnumManifest.AddEnum(enumManifestName, singleFile, "Single File");
            EnumManifest.AddEnum(enumManifestName, randomFromFolder, "Random from Folder");
            EnumManifest.AddEnum(enumManifestName, alphabeticalFromFolder, "Alphabetical filename sequence from Folder");
            EnumManifest.AddEnum(enumManifestName, chooseFromFolder, "Choose from Folder");
            EnumManifest.AddEnum(enumManifestName, randomFromBA, "Random from BrowserAssist");
            EnumManifest.AddEnum(enumManifestName, sequentialFromBA, "Sequential from BrowserAssist");
            EnumManifest.AddEnum(enumManifestName, chooseFromBA, "Choose from BrowserAssist");
            EnumManifest.AddEnum(enumManifestName, none, "None");
        }

        public static string GetDisplayVal(int fileSelectMode)
        {
            return EnumManifest.GetDisplayVal(enumManifestName, fileSelectMode);
        }

        public static int GetEnumVal(string fileSelectModeLabel)
        {
            return EnumManifest.GetEnumValFromDisplayVal(enumManifestName, fileSelectModeLabel);
        }

        public static List<string> displayValList
        {
            get
            {
                return (EnumManifest.GetDisplayValList(enumManifestName));
            }
        }
    }
    public static class NodePhysicsModificationMode
    {
        public const int noChange = 1;
        public const int defaultValue = 2;
        public const int customValue = 3;
        public static string enumManifestName
        {
            get { return "NodePhysicsModificationMode"; }
        }

        static NodePhysicsModificationMode()
        {
            EnumManifest.AddEnum(enumManifestName, noChange, "Do not modify");
            EnumManifest.AddEnum(enumManifestName, defaultValue,"Default", "Set to Default");
            EnumManifest.AddEnum(enumManifestName, customValue, "Custom", "Set to custom value...");
        }
    }
    public static class NodeBodyRegion
    {
        public const int head = 1;
        public const int torso = 2;
        public const int gens = 3;
        public const int limbs = 4;
    }
    public static class NodePhysicsType
    {
        public const int hold = 1;
        public const int link = 2;
        public const int compliance = 3;
        public const int jointDrive = 4;
        public const int maxVelocity = 5;
    }

    public static class NodeControlState
    {
        public const int on = 1;
        public const int comply = 2;
        public const int off = 3;
        public const int parentLink = 4;
        public const int physicsLink = 5;
        public const int hold = 6;
        public const int lockNode = 7;

        public const int noChange = 10;

        public static string enumManifestName
        {
            get { return "NodeControlState"; }
        }

        static NodeControlState()
        {
            EnumManifest.AddEnum(enumManifestName, on, "On");
            EnumManifest.AddEnum(enumManifestName, comply, "Comply");
            EnumManifest.AddEnum(enumManifestName, off, "Off");
            EnumManifest.AddEnum(enumManifestName, parentLink, "Parent Link");
            EnumManifest.AddEnum(enumManifestName, physicsLink, "Physics Link");
            EnumManifest.AddEnum(enumManifestName, hold, "Hold");
            EnumManifest.AddEnum(enumManifestName, lockNode, "Lock");
            EnumManifest.AddEnum(enumManifestName, noChange, "Do not change");

        }
    }
    public static class MultiNodeControlState
    {
        public const int onAllJoints = 1;
        public const int onKeyJoints = 2;
        public const int onKeyElbowKneeJoints = 3;
        public const int complyAllJoints = 4;
        public const int complyKeyJoints = 5;
        public const int complyKeyElbowKneeJoints = 6;
        public const int offAllJoints = 7;
        public const int custom = 10;

        public static string enumManifestName
        {
            get { return "MultiNodeControlState"; }
        }

        static MultiNodeControlState()
        {
            EnumManifest.AddEnum(enumManifestName, onAllJoints, "On: All Joints");
            EnumManifest.AddEnum(enumManifestName, onKeyJoints, "On: Key Joints");
            EnumManifest.AddEnum(enumManifestName, onKeyElbowKneeJoints, "On: Key + Elbow + Knee Joints");
            EnumManifest.AddEnum(enumManifestName, complyAllJoints, "Comply: All Joints");
            EnumManifest.AddEnum(enumManifestName, complyKeyJoints, "Comply: Key Joints");
            EnumManifest.AddEnum(enumManifestName, complyKeyElbowKneeJoints, "Comply: Key + Elbow + Knee Joints");

            EnumManifest.AddEnum(enumManifestName, offAllJoints, "Off: All Joints");

            EnumManifest.AddEnum(enumManifestName, custom, "Custom","Custom...");
        }
    }

    public static class VRControllerDoubleSelectMode
    {
        public const int togglePin = 1;
        public const int toggleHide = 2;
        public const int disabled = 3;

        public static string enumManifestName
        {
            get { return "VRControllerDoubleSelectMode"; }
        }

        static VRControllerDoubleSelectMode()
        {
            EnumManifest.AddEnum(enumManifestName, togglePin, "Toggle Wrist Detach");
            EnumManifest.AddEnum(enumManifestName, toggleHide, "Toggle Hide","Toggle Game Control UI Hide");
            EnumManifest.AddEnum(enumManifestName, disabled, "Disabled", "Disabled");
        }
    }

    public static class UserPrefShaderQuality
    {
        public const int low = 1;
        public const int medium = 2;
        public const int high = 3;

        public static string enumManifestName
        {
            get { return "UserPrefShaderQuality"; }
        }

        static UserPrefShaderQuality()
        {
            EnumManifest.AddEnum(enumManifestName, low, "Low");
            EnumManifest.AddEnum(enumManifestName, medium, "Medium");
            EnumManifest.AddEnum(enumManifestName, high, "High");
        }
    }

    public static class UserPrefMSAALevel
    {
        public const int off = 1;
        public const int x2 = 2;
        public const int x4 = 3;
        public const int x8 = 4;

        public static string enumManifestName
        {
            get { return "UserPrefMSAALevel"; }
        }

        static UserPrefMSAALevel()
        {
            EnumManifest.AddEnum(enumManifestName, off, "Off");
            EnumManifest.AddEnum(enumManifestName, x2, "2X");
            EnumManifest.AddEnum(enumManifestName, x4, "4X");
            EnumManifest.AddEnum(enumManifestName, x8, "8X");
        }
    }

    public static class UserPrefPixelLightCount
    {
        public const int zero = 1;
        public const int one = 2;
        public const int two = 3;
        public const int three = 4;
        public const int four = 5;
        public const int five = 6;
        public const int six = 7;

        public static string enumManifestName
        {
            get { return "UserPrefPixelLightCount"; }
        }

        static UserPrefPixelLightCount()
        {
            EnumManifest.AddEnum(enumManifestName, zero, "0");
            EnumManifest.AddEnum(enumManifestName, one, "1");
            EnumManifest.AddEnum(enumManifestName, two, "2");
            EnumManifest.AddEnum(enumManifestName, three, "3");
            EnumManifest.AddEnum(enumManifestName, four, "4");
            EnumManifest.AddEnum(enumManifestName, five, "5");
            EnumManifest.AddEnum(enumManifestName, six, "6");
        }
    }

    public static class UserPrefSmoothPasses
    {
        public const int zero = 1;
        public const int one = 2;
        public const int two = 3;
        public const int three = 4;
        public const int four = 5;


        public static string enumManifestName
        {
            get { return "UserPrefSmoothPasses"; }
        }

        static UserPrefSmoothPasses()
        {
            EnumManifest.AddEnum(enumManifestName, zero, "0");
            EnumManifest.AddEnum(enumManifestName, one, "1");
            EnumManifest.AddEnum(enumManifestName, two, "2");
            EnumManifest.AddEnum(enumManifestName, three, "3");
            EnumManifest.AddEnum(enumManifestName, four, "4");

        }
    }

    public static class UserPrefGlowEffects
    {
        public const int off = 1;
        public const int low = 2;
        public const int high = 3;

        public static string enumManifestName
        {
            get { return "UserPrefGlowEffects"; }
        }

        static UserPrefGlowEffects()
        {
            EnumManifest.AddEnum(enumManifestName, off, "Off");
            EnumManifest.AddEnum(enumManifestName, low, "Low");
            EnumManifest.AddEnum(enumManifestName, high, "High");
        }
    }

    public static class UserPrefPhysicsRate
    {
        public const int auto = 1;
        public const int hz45 = 2;
        public const int hz60 = 3;
        public const int hz72 = 4;
        public const int hz80 = 5;
        public const int hz90 = 6;
        public const int hz120 = 7;
        public const int hz144 = 8;
        public const int hz240 = 9;
        public const int hz288 = 10;

        public static string enumManifestName
        {
            get { return "UserPrefPhysicsRate"; }
        }

        static UserPrefPhysicsRate()
        {
            EnumManifest.AddEnum(enumManifestName, auto, "Auto");
            EnumManifest.AddEnum(enumManifestName, hz45, "45 HZ");
            EnumManifest.AddEnum(enumManifestName, hz60, "60 HZ");
            EnumManifest.AddEnum(enumManifestName, hz72, "72 HZ");
            EnumManifest.AddEnum(enumManifestName, hz80, "80 HZ");
            EnumManifest.AddEnum(enumManifestName, hz90, "90 HZ");
            EnumManifest.AddEnum(enumManifestName, hz120, "120 HZ");
            EnumManifest.AddEnum(enumManifestName, hz144, "144 HZ");
            EnumManifest.AddEnum(enumManifestName, hz240, "240 HZ");
            EnumManifest.AddEnum(enumManifestName, hz288, "288 HZ");
        }
    }

    public static class UserPrefPhysicsUpdateCap
    {
        public const int one = 1;
        public const int two = 2;
        public const int three = 3;

        public static string enumManifestName
        {
            get { return "UserPrefPhysicsUpdateCap"; }
        }

        static UserPrefPhysicsUpdateCap()
        {
            EnumManifest.AddEnum(enumManifestName, one, "1");
            EnumManifest.AddEnum(enumManifestName, two, "2");
            EnumManifest.AddEnum(enumManifestName, three, "3");

        }
    }

    public static class ACEMode
    {
        public const int original = 1;
        public const int enhanced = 2;

        public static string enumManifestName
        {
            get { return "ACEMode"; }
        }

        static ACEMode()
        {
            EnumManifest.AddEnum(enumManifestName, original, "Original");
            EnumManifest.AddEnum(enumManifestName, enhanced, "Enhanced");

        }
    }

    public static class TriggerFuncType
    {
        public const int onSceneLoaded = 1;
        public const int onAtomAdded = 2;
//        public const int onAtomRemoved = 3;
        public const int onBeforeSceneSaved = 4;
        public const int onAfterSceneSaved = 5;
        public const int onUIAStarted = 6;
        public const int onPhraseRecognized = 7;


        public static string enumManifestName
        {
            get { return "TriggerFuncType"; }
        }

        static TriggerFuncType()
        {
            EnumManifest.AddEnum(enumManifestName, onSceneLoaded, "onSceneLoaded","On Scene Loaded");
            EnumManifest.AddEnum(enumManifestName, onAtomAdded, "onAtomAdded", "On Atom Added");
//            EnumManifest.AddEnum(enumManifestName, onAtomRemoved, "onAtomRemoved", "On Atom Removed");
            EnumManifest.AddEnum(enumManifestName, onBeforeSceneSaved, "onBeforeSceneSaved", "On Before Scene Saved");
            EnumManifest.AddEnum(enumManifestName, onAfterSceneSaved, "onAfterSceneSaved","On After Scene Saved");
            EnumManifest.AddEnum(enumManifestName, onUIAStarted, "onUIAStarted", "On UIA Started");
            EnumManifest.AddEnum(enumManifestName, onPhraseRecognized, "onPhraseRecognized", "On Speech Recognized");

        }
    }

    public static class BAFilterParams
    {
        public const int tagGroupType = 1;
        public const int hidden = 2;
        public const int favorite =3;
        public const int newUpdated = 4;
        public const int creator = 5;
        public const int sortMode = 6;
        public const int selectMode = 7;

        public static string enumManifestName
        {
            get { return "BAFilterParams"; }
        }

        static BAFilterParams()
        {
            EnumManifest.AddEnum(enumManifestName, tagGroupType, "Resource Tags");
            EnumManifest.AddEnum(enumManifestName, hidden, "Hidden Resources");
            EnumManifest.AddEnum(enumManifestName, favorite, "Only Favorite Resources");
            EnumManifest.AddEnum(enumManifestName, newUpdated, "Only New Resources");
            EnumManifest.AddEnum(enumManifestName, creator, "Resource Creator/Local");
            EnumManifest.AddEnum(enumManifestName, sortMode, "Order by Mode");
            EnumManifest.AddEnum(enumManifestName, selectMode, "Select Mode");
        }
    }

    public static class BASelectModeFilter
    {
        public const int instant = BASelectModeEnum.instant;
        public const int single = BASelectModeEnum.single;
        public const int multi = BASelectModeEnum.multi;


        public static string enumManifestName
        {
            get { return "BASelectModeFilter"; }
        }

        static BASelectModeFilter()
        {
            EnumManifest.AddEnum(enumManifestName, instant, "Instant");
            EnumManifest.AddEnum(enumManifestName, single, "Single");
            EnumManifest.AddEnum(enumManifestName, multi, "Multi");
        }
    }

    public static class BATagGroupTypeFilter
    {
        public const int userDefault = BATagGroupTypeEnum.userDefault;
        public const int anyTags = BATagGroupTypeEnum.anyTags;
        public const int hiddenOnly = BATagGroupTypeEnum.hiddenOnly;
        public const int noTags = BATagGroupTypeEnum.noTags;
        public const int noUserTags = BATagGroupTypeEnum.noUserTags;
        public const int userTag = BATagGroupTypeEnum.userTag;

        public static string enumManifestName
        {
            get { return "BATagGroupTypeFilter"; }
        }

        static BATagGroupTypeFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, anyTags, "Any Tags");
            EnumManifest.AddEnum(enumManifestName, hiddenOnly, "Only Hidden");
            EnumManifest.AddEnum(enumManifestName, noTags, "No Tags");
            EnumManifest.AddEnum(enumManifestName, noUserTags, "No User Tags");
            EnumManifest.AddEnum(enumManifestName, userTag, "Specific User Tag...");
        }
    }

    public static class BAShowHiddenFilter
    {
        public const int userDefault = BAShowHiddenEnum.userDefault;
        public const int includeHidden = BAShowHiddenEnum.includeHidden;
        public const int excludeHidden = BAShowHiddenEnum.excludeHidden;

        public static string enumManifestName
        {
            get { return "BAShowHiddenFilter"; }
        }

        static BAShowHiddenFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, includeHidden, "Show Hidden");
            EnumManifest.AddEnum(enumManifestName, excludeHidden, "Exclude Hidden");

        }
    }
    public static class BAOnlyFavoriteFilter
    {
        public const int userDefault = BAOnlyFavoriteEnum.userDefault;
        public const int onlyFavorites = BAOnlyFavoriteEnum.onlyFavorites;
        public const int includeNotFavorites = BAOnlyFavoriteEnum.includeNotFavorites;

        public static string enumManifestName
        {
            get { return "BAOnlyFavoriteFilter"; }
        }

        static BAOnlyFavoriteFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, onlyFavorites, "Only Favorites");
            EnumManifest.AddEnum(enumManifestName, includeNotFavorites, "Include Non Favorites");

        }
    }

    public static class BAOnlyNewFilter
    {
        public const int userDefault = BAOnlyNewEnum.userDefault;
        public const int onlyNew = BAOnlyNewEnum.onlyNew;
        public const int includeNotNew = BAOnlyNewEnum.includeNotNew;

        public static string enumManifestName
        {
            get { return "BAOnlyNewFilter"; }
        }

        static BAOnlyNewFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, onlyNew, "Only New");
            EnumManifest.AddEnum(enumManifestName, includeNotNew, "Include Non New");

        }
    }

    public static class BACreatorTypeFilter
    {
        public const int userDefault = BACreatorTypeEnum.userDefault;
        public const int allPackageCreators = BACreatorTypeEnum.allPackageCreators;
        public const int localFolders = BACreatorTypeEnum.localFolders;
        public const int allLocalAndCreators = BACreatorTypeEnum.allLocalAndCreators;
        public const int specificCreator = BACreatorTypeEnum.specificCreator;

        public static string enumManifestName
        {
            get { return "BACreatorTypeFilter"; }
        }

        static BACreatorTypeFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, allPackageCreators, "Package Creators");
            EnumManifest.AddEnum(enumManifestName, localFolders, "Local Folders...");
            EnumManifest.AddEnum(enumManifestName, allLocalAndCreators, "Local & Packaged");
            EnumManifest.AddEnum(enumManifestName, specificCreator, "Specific Creator...");
        }
    }

    public static class BAResultsSortModeFilter
    {
        public const int userDefault = BAResultsSortModeEnum.userDefault;
        public const int AtoZ = BAResultsSortModeEnum.AtoZ;
        public const int ZtoA = BAResultsSortModeEnum.ZtoA;
        public const int packageFolder = BAResultsSortModeEnum.packageFolder;
        public const int newDateTime = BAResultsSortModeEnum.newDateTime;
        public const int reverseNewDateTime = BAResultsSortModeEnum.reverseNewDateTime;
        public const int updatedDateTime = BAResultsSortModeEnum.updatedDateTime;
        public const int reverseUpdatedDateTime = BAResultsSortModeEnum.reverseUpdatedDateTime;

        public static string enumManifestName
        {
            get { return "BAResultsSortModeFilter"; }
        }

        static BAResultsSortModeFilter()
        {
            EnumManifest.AddEnum(enumManifestName, userDefault, "User Default");
            EnumManifest.AddEnum(enumManifestName, AtoZ, "A to Z");
            EnumManifest.AddEnum(enumManifestName, ZtoA, "Z to A");
            EnumManifest.AddEnum(enumManifestName, packageFolder, "Package & Folder");
            EnumManifest.AddEnum(enumManifestName, newDateTime, "New Date");
            EnumManifest.AddEnum(enumManifestName, reverseNewDateTime, "New Date (Reverse)");
            EnumManifest.AddEnum(enumManifestName, updatedDateTime, "Updated Date");
            EnumManifest.AddEnum(enumManifestName, reverseUpdatedDateTime, "Updated Date (Reverse)");

        }
    }

    public static class BAResourceType
    {
        public const int scene = BAResourceTypeEnum.scene;
        public const int presetAppearance = BAResourceTypeEnum.presetAppearance;
        public const int presetAnimation = BAResourceTypeEnum.presetAnimation;
        public const int presetBreastPhys = BAResourceTypeEnum.presetBreastPhys;
        public const int presetClothing = BAResourceTypeEnum.presetClothing;
        public const int presetGeneral = BAResourceTypeEnum.presetGeneral;
        public const int presetGlutePhysics = BAResourceTypeEnum.presetGlutePhysics;
        public const int presetHair = BAResourceTypeEnum.presetHair;
        public const int presetMorphs = BAResourceTypeEnum.presetMorphs;
        public const int presetPlugins = BAResourceTypeEnum.presetPlugins;
        public const int presetPose = BAResourceTypeEnum.presetPose;
        public const int presetSkin = BAResourceTypeEnum.presetSkin;
        public const int personTexture = BAResourceTypeEnum.personTexture;
        public const int atomTexture = BAResourceTypeEnum.atomTexture;
        public const int presetAtom = BAResourceTypeEnum.presetAtom;
        public const int plugins = BAResourceTypeEnum.plugins;
        public const int subScenes = BAResourceTypeEnum.subScenes;
        public const int femaleClothingItems = BAResourceTypeEnum.femaleClothingItems;
        public const int maleClothingItems = BAResourceTypeEnum.maleClothingItems;
        public const int cua = BAResourceTypeEnum.cua;
        public const int clothingItemPresets = BAResourceTypeEnum.clothingItemPresets;
        public const int presetSceneSessionPlugins = BAResourceTypeEnum.presetSceneSessionPlugins;
        public const int audio = BAResourceTypeEnum.audio;
        public const int femaleHair = BAResourceTypeEnum.femaleHairItems;
        public const int maleHair = BAResourceTypeEnum.maleHairItems;
        public const int hairItemPresets = BAResourceTypeEnum.hairItemPresets;

        public static string enumManifestName
        {
            get { return "BAResourceType"; }
        }
        static BAResourceType()
        {
            EnumManifest.AddEnum(enumManifestName, scene, "Scene");
            EnumManifest.AddEnum(enumManifestName, presetAppearance, "Preset Appearance");
            EnumManifest.AddEnum(enumManifestName, presetAnimation, "Preset Animation");
            EnumManifest.AddEnum(enumManifestName, presetBreastPhys, "Preset Breast Physics");
            EnumManifest.AddEnum(enumManifestName, presetClothing, "Preset Clothing");
            EnumManifest.AddEnum(enumManifestName, presetGlutePhysics, "Preset Glute Physics");
            EnumManifest.AddEnum(enumManifestName, presetGeneral, "Preset General");
            EnumManifest.AddEnum(enumManifestName, presetHair, "Preset Hair");
            EnumManifest.AddEnum(enumManifestName, presetMorphs, "Preset Morphs");
            EnumManifest.AddEnum(enumManifestName, presetPlugins, "Preset Plugins");
            EnumManifest.AddEnum(enumManifestName, presetPose, "Preset Pose");
            EnumManifest.AddEnum(enumManifestName, presetSkin, "Preset Skin");
            EnumManifest.AddEnum(enumManifestName, presetAtom, "Preset Atom");
            EnumManifest.AddEnum(enumManifestName, plugins, "Plugins");
            EnumManifest.AddEnum(enumManifestName, subScenes, "SubScenes");
            EnumManifest.AddEnum(enumManifestName, femaleClothingItems, "Clothing (Female)");
            EnumManifest.AddEnum(enumManifestName, maleClothingItems, "Clothing (Male)");
            EnumManifest.AddEnum(enumManifestName, cua, "Custom Unity Assets");
            EnumManifest.AddEnum(enumManifestName, clothingItemPresets, "Clothing Item Presets");
            EnumManifest.AddEnum(enumManifestName, presetSceneSessionPlugins, "Scene & Session Plugin Presets");
            EnumManifest.AddEnum(enumManifestName, audio, "Audio");
            EnumManifest.AddEnum(enumManifestName, femaleHair, "Hair (Female)");
            EnumManifest.AddEnum(enumManifestName, maleHair, "Hair (Male)");
            EnumManifest.AddEnum(enumManifestName, hairItemPresets, "Hair Item Presets");
        }

    }

}
