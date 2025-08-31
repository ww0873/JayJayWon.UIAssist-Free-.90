using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using System.Text.RegularExpressions;
using System.Collections;

namespace JayJayWon
{
    public class LeapTouchControl
    {
        private int _handLR;
        public Transform _indexFingerTipTrans = null;
        public Transform _indexFingerMidTrans = null;
        public Transform _indexFingerBaseTrans = null;
        public Transform _thumbTipTrans = null;
        public Transform _ringFingerBaseTrans = null;
        public Transform _ringFingerMidTrans = null;
        public Transform _middleFingerBaseTrans = null;
        public Transform _middleFingerMidTrans = null;
        public Transform _controllerTrans = null;

        public Transform _vrController = null;

        private bool _pinched = false;
        private bool _pinchConfirmed = false;
        private bool _pistolGesture = false;
        private bool _pistolGestureConfirmed = false;
        private bool _okGesture = false;
        private bool _okGestureConfirmed = false;

        private float _timeHandLastSeen = 0f;
        private float _timePinchStarted = 0f;
        private float _timePinchEnded = 0f;
        private float _timePistolGestureStarted = 0f;
        private float _timPistolGestureEnded = 0f;
        private float _timeOKGestureStarted = 0f;
        private float _timeOKGestureEnded = 0f;

        private Leap.Hand _leapHand;
        public bool _pinchVRMoveActived = false;
        public bool _pinchVRMoveDeActived = false;

        private bool _atomVRMoveModePauseActive = false;
        private bool _aceScrollModeActive = false;
        private float _aceScrollInitialValue;
        private Vector3 _aceScrollInitialPosition;

        private bool _cipScrollModeActive = false;
        private float _cipScrollInitialValue;
        private Vector3 _cipScrollInitialPosition;

        private bool _gasScrollModeActive = false;
        private float _gasScrollInitilValue;
        private Vector3 _gasScrollInitialPosition;

        private bool _tasScrollModeActive = false;
        private float _tasScrollInitilValue;
        private Vector3 _tasScrollInitialPosition;

        public bool _pinMoveModeActive = false;

        public bool _moveCameraModeActive = false;
        private Vector3 _moveCamInitialWristPosition;
        private Vector3 _moveCamInitialWristForwardVector;

        bool _isVisble = false;

        bool _cameraPanning = false;
        bool _cameraRotating = false;
        string _cameraRotatingPivotAtom = "";

        private Transform _wristTrans;

        public LeapTouchControl(int handLR)
        {
            try
            {
                _handLR = handLR;
                InitialiseFingerTipTransforms();
            }
            catch (Exception e) { SuperController.LogError("Exception caught: " + e); }
        }

        public void InitialiseFingerTipTransforms()
        {
            string prefix = "L";
            Transform leapHand = SuperController.singleton.leapHandLeft;
            _controllerTrans = SuperController.singleton.leftControllerCamera?.transform;
            _vrController = SuperController.singleton.leftHandAlternate;
            if (_handLR == LeftRight.right)
            {
                prefix = "R";
                leapHand = SuperController.singleton.leapHandRight;
                _controllerTrans = SuperController.singleton.rightControllerCamera?.transform;
                _vrController = SuperController.singleton.rightHandAlternate;
            }
            if (leapHand != null)
            {
                Leap.Unity.RiggedHand rh = leapHand.parent.gameObject.GetComponent<Leap.Unity.RiggedHand>();

                _leapHand = rh.GetLeapHand();
                if (_leapHand != null)
                {
                    _wristTrans = leapHand?.Find(prefix + "_Arm_Cut")?.Find(prefix + "_Wrist");
                    _indexFingerBaseTrans = _wristTrans?.Find(prefix + "_Finger_Index_A");
                    _indexFingerMidTrans = _indexFingerBaseTrans?.Find(prefix + "_Finger_Index_B");
                    _indexFingerTipTrans = _indexFingerMidTrans.Find(prefix + "_Finger_Index_C");

                    _ringFingerBaseTrans = _wristTrans?.Find(prefix + "_Finger_Ring_A");
                    _ringFingerMidTrans = _ringFingerBaseTrans?.Find(prefix + "_Finger_Ring_B");
                    _middleFingerBaseTrans = _wristTrans?.Find(prefix + "_Finger_Middle_A");
                    _middleFingerMidTrans = _middleFingerBaseTrans?.Find(prefix + "_Finger_Middle_B");

                    _thumbTipTrans = _wristTrans?.Find(prefix + "_Finger_Thumb_A")?.Find(prefix + "_Finger_Thumb_B")?.Find(prefix + "_Finger_Thumb_C");
                }
            }

        }

        private void SetLeapHandEnabled(bool enabled)
        {
            int leapAutoEnable = LeapMotionControlTool.leapMotionAutoEnableDisableJSE.val;
            if (_handLR == LeftRight.left)
            {
                if (leapAutoEnable == LeftRight.left || leapAutoEnable == LeftRight.both) UserPreferences.singleton.leapHandModelControl.leftHandEnabled = enabled;
            }
            else if (_handLR == LeftRight.right)
            {
                if (leapAutoEnable == LeftRight.right || leapAutoEnable == LeftRight.both) UserPreferences.singleton.leapHandModelControl.rightHandEnabled = enabled;
            }
        }

        public void Update()
        {
            try
            {
                float worldScale = SuperController.singleton.worldScale;
                if (!UIAGlobals.vrActive) worldScale = 1f;
                InitialiseFingerTipTransforms();

                Transform playerHeadTransform = CameraTarget.centerTarget.transform;
                Vector3 playerLookingVector = playerHeadTransform.forward;
                Vector3 directionToTarget = _thumbTipTrans.position - playerHeadTransform.position;
                float inViewAngle = Vector3.Angle(playerLookingVector, directionToTarget);

                if (_indexFingerTipTrans != null && _thumbTipTrans != null && _ringFingerMidTrans != null && _leapHand != null && _leapHand.TimeVisible != _timeHandLastSeen)
                {
                    _isVisble = true;
                    float pinchDistance = Vector3.Distance(_indexFingerTipTrans.position + (_indexFingerTipTrans.up * UIAConsts._leapFingerTipOffet * worldScale), _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet * worldScale));
                    float ringMidFingerToThumbTipDistance = Vector3.Distance(_ringFingerMidTrans.position, _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet * worldScale));
                    float thumbMidToIndexBaseDistance = Vector3.Distance(_thumbTipTrans.position, _indexFingerBaseTrans.position);
                    float thumbMidToIndexMidDistance = Vector3.Distance(_thumbTipTrans.position, _indexFingerMidTrans.position);
                    float indexFingerBendAngle = Vector3.Angle(_indexFingerBaseTrans.up, _indexFingerMidTrans.up);
                    float middleFingerBendAngle = Vector3.Angle(_middleFingerBaseTrans.up, _middleFingerMidTrans.up);
                    float controllerToWristDistance = Vector3.Distance(_wristTrans.position, SuperController.singleton.rightControllerCamera.transform.position);
                    float middleIndexFingerDiffAngle = Vector3.SignedAngle(_indexFingerBaseTrans.up, _middleFingerBaseTrans.up, _indexFingerBaseTrans.right);
                    float ringIndexFingerDiffAngle = Vector3.SignedAngle(_indexFingerBaseTrans.up, _ringFingerBaseTrans.up, _indexFingerBaseTrans.right);

                    Vector3 wristPos = new Vector3(_leapHand.WristPosition.x, _leapHand.WristPosition.y, _leapHand.WristPosition.z);
                    float leapHandToVRControllerdistance = Vector3.Distance(_vrController.position, wristPos);

                    if (leapHandToVRControllerdistance > 0.3f && LeapMotionControlTool.leapMotionControlActiveJSB.val) SetLeapHandEnabled(true);
                    else if (leapHandToVRControllerdistance < 0.15f && LeapMotionControlTool.leapMotionControlActiveJSB.val ) SetLeapHandEnabled(false);

                    if (_pinched && pinchDistance > (0.04f * worldScale) && inViewAngle < 50f)
                    {
                        if (_pinchConfirmed && _timePinchEnded == -1f) _timePinchEnded = 0f;
                        _pinched = false;
                        _timePinchStarted = -1f;
                    }
                    else if (!_pinched && pinchDistance <= (0.03f * worldScale) && inViewAngle < 40f)
                    {
                        if (!_pinchConfirmed && _timePinchStarted == -1f) _timePinchStarted = 0f;
                        _pinched = true;
                        _timePinchEnded = -1f;
                    }

                    if (!_okGesture && _pinched && indexFingerBendAngle > 50f && thumbMidToIndexBaseDistance > (0.05f * worldScale) && thumbMidToIndexBaseDistance > (0.05f * worldScale) && controllerToWristDistance > (0.5f * worldScale) && inViewAngle < 30f && (middleIndexFingerDiffAngle > 40f || ringIndexFingerDiffAngle > 40f))
                    {
                        if (!_okGestureConfirmed && _timeOKGestureStarted == -1f) _timeOKGestureStarted = 0f;
                        _okGesture = true;
                        _timeOKGestureEnded = -1f;
                    }
                    else if (_okGesture && inViewAngle < 50f && (!_pinched || indexFingerBendAngle < 40f || thumbMidToIndexBaseDistance < (0.04f * worldScale) || ringIndexFingerDiffAngle < 0f || middleIndexFingerDiffAngle < 0f))
                    {
                        if (_okGestureConfirmed && _timeOKGestureEnded == -1f) _timeOKGestureEnded = 0f;
                        _okGesture = false;
                        _timeOKGestureStarted = -1f;
                    }


                    if (_pistolGesture && ringMidFingerToThumbTipDistance > (0.04f * worldScale) && inViewAngle < 50f)
                    {
                        if (_pistolGestureConfirmed && _timPistolGestureEnded == -1f) _timPistolGestureEnded = 0f;
                        _pistolGesture = false;
                        _timePistolGestureStarted = -1f;
                    }
                    else if (!_pistolGesture && ringMidFingerToThumbTipDistance <= (0.02f * worldScale) && inViewAngle < 40f && indexFingerBendAngle < 10f && middleFingerBendAngle < 10f)
                    {
                        if (!_pistolGestureConfirmed && _timePistolGestureStarted == -1f) _timePistolGestureStarted = 0f;
                        _pistolGesture = true;
                        _timPistolGestureEnded = -1f;
                    }

                    if (_okGesture && !_okGestureConfirmed)
                    {
                        if (_timeOKGestureStarted > 0.05f)
                        {
                            //                           SuperController.LogMessage("OK Confirmed " + _handLR);

                            _okGestureConfirmed = true;
                            _timeOKGestureStarted = -1f;
                            OKGestureStarted();
                        }
                        else _timeOKGestureStarted += Time.deltaTime;
                    }
                    else if (!_okGesture && _okGestureConfirmed)
                    {
                        if (_timeOKGestureEnded > 0.02f)
                        {
                            //                            SuperController.LogMessage("OK End Confirmed " + _handLR);
                            _okGestureConfirmed = false;
                            _timeOKGestureEnded = -1f;
                            OKGestureFinished();
                        }
                        else _timeOKGestureEnded += Time.deltaTime;
                    }

                    if (_pinched && !_pinchConfirmed)
                    {
                        if (_timePinchStarted > 0.05f)
                        {
                            //                            SuperController.LogMessage("Click Confirmed " + _handLR);

                            _pinchConfirmed = true;
                            _timePinchStarted = -1f;
                            PinchStarted();
                        }
                        else _timePinchStarted += Time.deltaTime;
                    }
                    else if (!_pinched && _pinchConfirmed)
                    {
                        if (_timePinchEnded > 0.05f)
                        {
                            //                           SuperController.LogMessage("Click End Confirmed " + _handLR);
                            _pinchConfirmed = false;
                            _timePinchEnded = -1f;
                            PinchEnded();
                        }
                        else _timePinchEnded += Time.deltaTime;
                    }

                    if (_pistolGesture && !_pistolGestureConfirmed)
                    {
                        if (_timePistolGestureStarted > 0.05f)
                        {
                            //                            SuperController.LogMessage("Pistol Confirmed " + _handLR);

                            _pistolGestureConfirmed = true;
                            _timePistolGestureStarted = -1f;
                            PistolGestureStarted();
                        }
                        else _timePistolGestureStarted += Time.deltaTime;
                    }
                    else if (!_pistolGesture && _pistolGestureConfirmed)
                    {
                        if (_timPistolGestureEnded > 0.05f)
                        {
                            //                           SuperController.LogMessage("Pistol End Confirmed " + _handLR);
                            _pistolGestureConfirmed = false;
                            _timPistolGestureEnded = -1f;
                            PistolGestureEnded();
                        }
                        else _timPistolGestureEnded += Time.deltaTime;
                    }

                    _timeHandLastSeen = _leapHand.TimeVisible;
                }
                else _isVisble = false;

                if (_aceScrollModeActive && _isVisble) UpdateACEScrollbar();
                if (_gasScrollModeActive && _isVisble) UpdateGASScrollbar();
                if (_tasScrollModeActive && _isVisble) UpdateTASScrollbar();
                if (_cipScrollModeActive && _isVisble) UpdateClothItemPresetScrollbar();
                if (_moveCameraModeActive && _isVisble && !_atomVRMoveModePauseActive && !_aceScrollModeActive && !_cipScrollModeActive && !_gasScrollModeActive && !_pinMoveModeActive && !_tasScrollModeActive && LeapMotionControlTool.leapFreeMoveControlActiveJSB.val) UpdateMoveCamera();
            }
            catch (Exception e) { SuperController.LogError("Exception caught: " + e); }
        }
        private void UpdateMoveCamera()
        {
            //            if (GetLeapHandEnabled())
            {
                if (_cameraPanning) _moveCamInitialWristForwardVector = _wristTrans.forward;
                else if (_cameraRotating) _moveCamInitialWristPosition = _wristTrans.position;

                var sc = SuperController.singleton;
                var navigationRig = sc.navigationRig;
                float worldScale = SuperController.singleton.worldScale;

                float angleChange = Vector3.SignedAngle(_moveCamInitialWristForwardVector, _wristTrans.forward, Vector3.up);
                Vector3 direction = _moveCamInitialWristPosition - _wristTrans.position;

                if (direction.magnitude > (0.04f * worldScale))
                {
                    direction = direction.normalized * Mathf.Clamp(direction.magnitude - (0.04f * worldScale), 0f, (0.07f * worldScale));

                    var position = navigationRig.position;
                    position += direction * ((0f - Time.deltaTime) * 20f / worldScale);
                    var up = navigationRig.up;
                    var delta = position - navigationRig.position;
                    var upDelta = Vector3.Dot(delta, up);
                    position += up * (0f - upDelta);
                    navigationRig.position = position;
                    sc.playerHeightAdjust += upDelta;

                    _moveCamInitialWristPosition += delta;

                    if (TargetControl._atomVRMoveActive && !TargetControl._atomVRMovePaused) TargetControl._atomVRMoveControllerLastPosition += delta;

                    _cameraPanning = true;
                    _cameraRotating = false;
                    _cameraRotatingPivotAtom = "";
                }
                else if (Mathf.Abs(angleChange) > 20f)
                {
                    var monitorCenterCameraTransform = sc.MonitorCenterCamera.transform;

                    float cameraAngleRotation;
                    if (angleChange > 0) cameraAngleRotation = Time.deltaTime * (angleChange - 15f) * 3.5f;
                    else cameraAngleRotation = Time.deltaTime * (angleChange + 15f) * 3.5f;

                    Transform cameraT = SuperController.singleton.lookCamera.transform;
                    Vector3 rotationPivotPoint;

                    if (_cameraRotating)
                    {
                        if (_cameraRotatingPivotAtom == "") rotationPivotPoint = cameraT.position;
                        else
                        {
                            Atom person = SuperController.singleton.GetAtomByUid(_cameraRotatingPivotAtom);
                            if (person != null) rotationPivotPoint = person.mainController.transform.position;
                            else
                            {
                                rotationPivotPoint = cameraT.position;
                                _cameraRotatingPivotAtom = "";
                            }
                        }
                    }
                    else if (LeapMotionControlTool.leapFreeMoveFemaleRotationActiveJSB.val && LeapMotionControlTool.leapFreeMoveMaleRotationActiveJSB.val && TargetControl._lastViewedPersonInView && TargetControl.lastViewedPerson != "")
                    {
                        rotationPivotPoint = SuperController.singleton.GetAtomByUid(TargetControl.lastViewedPerson).mainController.transform.position;
                        _cameraRotatingPivotAtom = TargetControl.lastViewedPerson;
                    }
                    else if (LeapMotionControlTool.leapFreeMoveFemaleRotationActiveJSB.val && TargetControl._lastViewedFemaleInView && TargetControl.lastViewedFemale != "")
                    {
                        rotationPivotPoint = SuperController.singleton.GetAtomByUid(TargetControl.lastViewedFemale).mainController.transform.position;
                        _cameraRotatingPivotAtom = TargetControl.lastViewedFemale;
                    }
                    else if (LeapMotionControlTool.leapFreeMoveMaleRotationActiveJSB.val && TargetControl._lastViewedMaleInView && TargetControl.lastViewedMale != "")
                    {
                        rotationPivotPoint = SuperController.singleton.GetAtomByUid(TargetControl.lastViewedMale).mainController.transform.position;
                        _cameraRotatingPivotAtom = TargetControl.lastViewedMale;
                    }
                    else
                    {
                        rotationPivotPoint = cameraT.position;
                        _cameraRotatingPivotAtom = "";
                    }

                    navigationRig.RotateAround(rotationPivotPoint, Vector3.up, cameraAngleRotation);

                    _moveCamInitialWristForwardVector = Quaternion.AngleAxis(cameraAngleRotation, Vector3.up) * _moveCamInitialWristForwardVector;

                    Transform vrHandTransform = null;
                    if (TargetControl._atomVRMoveControllerLorR == LeftRight.left) vrHandTransform = SuperController.singleton.leftHand;
                    else if (TargetControl._atomVRMoveControllerLorR == LeftRight.right) vrHandTransform = SuperController.singleton.rightHand;

                    if (TargetControl._atomVRMoveActive && !TargetControl._atomVRMovePaused)
                    {
                        TargetControl._atomVRMoveControllerLastRotation = vrHandTransform.rotation;
                        TargetControl._atomVRMoveControllerLastPosition = vrHandTransform.position;
                    }

                    _cameraPanning = false;
                    _cameraRotating = true;
                }
                else
                {
                    _cameraPanning = false;
                    _cameraRotating = false;
                    _cameraRotatingPivotAtom = "";
                }

                sc.SyncMonitorRigPosition();
            }

        }
        private LeapTouchControl GetOtherControl()
        {
            if (_handLR == LeftRight.left) return (GameControlUI._rightHLeapControl);
            else return (GameControlUI._leftHLeapControl);
        }
        private void UpdateACEScrollbar()
        {
            if (GameControlUI.gameControlDisplayMode == GameControlDisplayModes.ace)
                GridsDisplay._uiActiveClothingEditor.OffsetScrollBarValueByYMovement(_aceScrollInitialValue, _aceScrollInitialPosition, _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet));
            else _aceScrollModeActive = false;
        }
        private void UpdateClothItemPresetScrollbar()
        {
            if (GameControlUI.gameControlDisplayMode == GameControlDisplayModes.clothItemPresetSelect)
                GridsDisplay._uiClothItemPresetSelector.OffsetScrollBarValueByYMovement(_cipScrollInitialValue, _cipScrollInitialPosition, _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet));
            else _cipScrollModeActive = false;
        }
        private void UpdateGASScrollbar()
        {
            if (GameControlUI.gridsDisplay._gasButtonScrollListGO != null)
                GameControlUI.gridsDisplay.OffsetGASScrollBarValueByYMovement(_gasScrollInitilValue, _gasScrollInitialPosition, _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet));
            else _gasScrollModeActive = false;
        }
        private void UpdateTASScrollbar()
        {
            if (GridsDisplay._uiTargetAtomSelector._tasScrollListGO != null)
                GridsDisplay._uiTargetAtomSelector.OffsetScrollBarValueByYMovement(_tasScrollInitilValue, _tasScrollInitialPosition, _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet));
            else _tasScrollModeActive = false;
        }

        private void PistolGestureStarted()
        {
            /*           if (!GetOtherControl()._moveCameraModeActive)
                       {
                           _moveCameraModeActive = true;
                           Leap.Unity.RiggedHand rh = SuperController.singleton.leapHandRight.parent.gameObject.GetComponent<Leap.Unity.RiggedHand>();

                           _moveCamInitialWristPosition = _wristTrans.position;
                           _moveCamInitialWristForwardVector = _wristTrans.forward;
                       }*/
        }
        private void PistolGestureEnded()
        {
            //           if (_moveCameraModeActive) _moveCameraModeActive = false;
        }

        private void OKGestureStarted()
        {
            if (TargetControl._atomVRMoveActive && TargetControl._atomVRMoveControllerLorR == _handLR && TargetControl._atomVRMoveLeapActivated) _pinchVRMoveActived = true;
            else if (TargetControl._atomVRMoveLeapActivated && TargetControl._atomVRMoveControllerLorR == _handLR) _atomVRMoveModePauseActive = true;
            else if (!GetOtherControl()._moveCameraModeActive && LeapMotionControlTool.leapFreeMoveControlActiveJSB.val)
            {
                _moveCameraModeActive = true;
                Leap.Unity.RiggedHand rh = SuperController.singleton.leapHandRight.parent.gameObject.GetComponent<Leap.Unity.RiggedHand>();

                _moveCamInitialWristPosition = _wristTrans.position;
                _moveCamInitialWristForwardVector = _wristTrans.forward;
            }
        }
        private void OKGestureFinished()
        {
            if (_atomVRMoveModePauseActive) _atomVRMoveModePauseActive = false;
            if (_moveCameraModeActive) _moveCameraModeActive = false;
            if (TargetControl._atomVRMoveActive && TargetControl._atomVRMoveControllerLorR == _handLR && TargetControl._atomVRMoveLeapActivated) _pinchVRMoveDeActived = true;
        }

        private void PinchStarted()
        {
            Vector3 thumbTipPos = _thumbTipTrans.position + (_thumbTipTrans.up * UIAConsts._leapFingerTipOffet);

            if (GameControlUI.gridsActivated && GameControlUI.gameControlDisplayMode == GameControlDisplayModes.ace && GridsDisplay._uiActiveClothingEditor.GetXYDistanceToScrollBar(thumbTipPos, 15f) < 30f)
            {
                _aceScrollModeActive = true;
                _aceScrollInitialPosition = thumbTipPos;
                _aceScrollInitialValue = GridsDisplay._uiActiveClothingEditor.GetScrollBarValue();
            }
            else if (GameControlUI.gridsActivated && GameControlUI.gameControlDisplayMode == GameControlDisplayModes.clothItemPresetSelect && GridsDisplay._uiClothItemPresetSelector.GetXYDistanceToScrollBar(thumbTipPos, 15f) < 30f)
            {
                _cipScrollModeActive = true;
                _cipScrollInitialPosition = thumbTipPos;
                _cipScrollInitialValue = GridsDisplay._uiClothItemPresetSelector.GetScrollBarValue();
            }
            else if (GameControlUI.gridsDisplay._gasButtonScrollListGO != null && GameControlUI.gridsDisplay.GetXYDistanceToGASScrollBar(thumbTipPos, 15f) < 30f)
            {
                _gasScrollModeActive = true;
                _gasScrollInitialPosition = thumbTipPos;
                _gasScrollInitilValue = GameControlUI.gridsDisplay.GetGASScrollBarValue();
            }
            else if (GameControlUI.gridsActivated && GameControlUI.gameControlDisplayMode == GameControlDisplayModes.atomSelect && GridsDisplay._uiTargetAtomSelector.GetXYDistanceToScrollBar(thumbTipPos, 15f) < 30f)
            {
                _tasScrollModeActive = true;
                _tasScrollInitialPosition = thumbTipPos;
                _tasScrollInitilValue = GridsDisplay._uiTargetAtomSelector.GetScrollBarValue();
            }
            else if (TargetControl.GetXYDistanceToPinButton(thumbTipPos, 50f) < 50f)
            {
                _pinMoveModeActive = true;
                GridsControlDisplay.TogglePinClickDown(_handLR);

            }

        }

        private void PinchEnded()
        {
            if (_aceScrollModeActive) _aceScrollModeActive = false;
            if (_gasScrollModeActive) _gasScrollModeActive = false;
            if (_tasScrollModeActive) _tasScrollModeActive = false;
            if (_cipScrollModeActive) _cipScrollModeActive = false;
            if (_pinMoveModeActive)
            {
                GridsControlDisplay._timeLastPinButtonClickDown = 0f;
                GridsControlDisplay.TogglePinClickFinish();
                _pinMoveModeActive = false;
            }

        }
    }

    public static class TargetControl
    {
        public static string lastViewedMale = "";
        public static string lastViewedFemale = "";
        public static string lastViewedPerson = "";
        public static string lastViewedAtom = "";
        public static string lastViewedNonPerson = "";

        public static string lastSelectedAtom = "";
        public static string lastSelectedMale = "";
        public static string lastSelectedFemale = "";
        public static string lastSelectedPerson = "";
        public static string lastSelectedNonPerson = "";

        public static bool _lastViewedMaleInView = false;
        public static bool _lastViewedFemaleInView = false;
        public static bool _lastViewedPersonInView = false;
        public static bool _lastViewedAtomInView = false;
        public static bool _lastViewedNonPersonInView = false;

        public static bool _atomVRMoveActive = false;
        public static bool _atomVRMovePaused = true;
        public static bool _atomVRMoveLeapActivated = false;
        public static float _atomVRMoveStartTime = 0f;
        public static string _atomVRMoveAtomName = "";
        public static int _atomVRMoveControllerLorR = LeftRight.left;

        public static Vector3 _atomVRMoveControllerLastPosition = new Vector3();
        public static Quaternion _atomVRMoveControllerLastRotation = new Quaternion();
        public static bool _currentVRMovelockedPositionX = false;
        public static bool _currentVRMovelockedPositionY = false;
        public static bool _currentVRMovelockedPositionZ = false;
        public static bool _currentVRMovelockedRotationX = false;
        public static bool _currentVRMovelockedRotationY = false;
        public static bool _currentVRMovelockedRotationZ = false;

        public static Dictionary<string, string> lastViewedCTGDic;

        public static Dictionary<string, ActiveClothingList> atomActiveClothingDictionary
        {
            get { return ActiveClothingList.atomActiveClothingDictionary; }
        }

        static TargetControl()
        {
            lastViewedCTGDic = new Dictionary<string, string>();
        }

        public static void OnSceneLoaded()
        {
            lastViewedAtom = "";
            lastSelectedAtom = "";
            lastViewedPerson = "";
            lastSelectedPerson = "";
            lastViewedFemale = "";
            lastSelectedFemale = "";
            lastSelectedMale = "";
            lastViewedMale = "";
            lastSelectedNonPerson = "";
            lastViewedNonPerson = "";

            var keys = new List<string>(lastViewedCTGDic.Keys);
            foreach (string key in keys) lastViewedCTGDic[key] = "";
        }
        public static void AtomNameUpdate(string oldName, string newName)
        {
            if (lastViewedAtom == oldName)lastViewedAtom = newName;
            if (lastViewedPerson == oldName)lastViewedPerson = newName;
            if (lastViewedFemale == oldName) lastViewedFemale = newName;
            if (lastViewedMale == oldName)lastViewedMale = newName;
            if (lastViewedNonPerson == oldName) lastViewedNonPerson = newName;
            if (lastSelectedAtom == oldName) lastSelectedAtom = newName;
            if (lastSelectedPerson == oldName) lastSelectedPerson = newName;
            if (lastSelectedFemale == oldName) lastSelectedFemale = newName;
            if (lastSelectedMale == oldName) lastSelectedMale = newName;
            if (lastSelectedNonPerson == oldName) lastSelectedNonPerson = newName;

            var keys = new List<string>(lastViewedCTGDic.Keys);
            foreach (string key in keys) if (lastViewedCTGDic[key] == oldName) lastViewedCTGDic[key] = newName;

            if (_atomVRMoveAtomName == oldName) _atomVRMoveAtomName = newName;

        }
        public static void AtomRemovedUpdate(Atom atom)
        {
            string atomName = atom.name;
            if (lastViewedAtom == atomName) lastViewedAtom = "";
            if (lastViewedPerson == atomName) lastViewedPerson = "";
            if (lastViewedFemale == atomName) lastViewedFemale = "";
            if (lastViewedMale == atomName) lastViewedMale = "";
            if (lastViewedNonPerson == atomName) lastViewedNonPerson = "";
            if (lastSelectedAtom == atomName) lastSelectedAtom = "";
            if (lastSelectedPerson == atomName) lastSelectedPerson = "";
            if (lastSelectedFemale == atomName) lastSelectedFemale = "";
            if (lastSelectedMale == atomName) lastSelectedMale = "";
            if (lastSelectedNonPerson == atomName) lastSelectedNonPerson = "";

            var keys = new List<string>(lastViewedCTGDic.Keys);
            foreach (string key in keys) if (lastViewedCTGDic[key] == atomName) lastViewedCTGDic[key] = "";

            if (_atomVRMoveAtomName == atomName) _atomVRMoveAtomName = "";
        }

        public static void UpdateSelectedAtom()
        {
            Atom atom = SuperController.singleton.GetSelectedAtom();
            if (atom != null)
            {
                lastSelectedAtom = atom.name;
                if (atom.type == "Person")
                {

                    lastSelectedPerson = atom.name;
                    if (AtomUtils.IsMale(atom)) lastSelectedMale = atom.name;
                    else lastSelectedFemale = atom.name;
                }
                else lastSelectedNonPerson = atom.name;
            }
        }

        public static string GetClosestGazeTarget(List<GazeTarget> gazeTargetsNarrowFOVList, List<GazeTarget> gazeTargetsWideFOVList)
        {
            string atomName = "";

            if (gazeTargetsNarrowFOVList.Count > 0)
            {
                float distance = -1f;
                foreach (GazeTarget gazeTarget in gazeTargetsNarrowFOVList)
                {
                    if (distance == -1f || gazeTarget.distance < distance)
                    {
                        atomName = gazeTarget.atomName;
                        distance = gazeTarget.distance;
                    }
                }
            }
            else if (gazeTargetsWideFOVList.Count > 0)
            {
                float angle = -1f;
                foreach (GazeTarget gazeTarget in gazeTargetsWideFOVList)
                {
                    if (angle == -1f || gazeTarget.angle < angle)
                    {
                        atomName = gazeTarget.atomName;
                        angle = gazeTarget.angle;
                    }
                }
            }
            return (atomName);
        }

        public static void UpdateGazeTargets()
        {
            if (!SuperController.singleton.isLoading)
            {
                List<GazeTarget> gazeAtomTargetsNarrowFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeAtomTargetsWideFOVList = new List<GazeTarget>();
                List<GazeTarget> gazePersonTargetsNarrowFOVList = new List<GazeTarget>();
                List<GazeTarget> gazePersonTargetsWideFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeNonPersonTargetsNarrowFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeNonPersonTargetsWideFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeFemaleTargetsNarrowFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeFemaleTargetsWideFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeMaleTargetsNarrowFOVList = new List<GazeTarget>();
                List<GazeTarget> gazeMaleTargetsWideFOVList = new List<GazeTarget>();

                Dictionary<CustomTargetGroupType, List<GazeTarget>> gazeCGTNarrowFOVDic = new Dictionary<CustomTargetGroupType, List<GazeTarget>>();
                Dictionary<CustomTargetGroupType, List<GazeTarget>> gazeCGTWideFOVDic = new Dictionary<CustomTargetGroupType, List<GazeTarget>>();
                foreach (CustomTargetGroupType cgt in CustomTargetGroupSettings.customTargetGroupTypeList)
                {
                    gazeCGTNarrowFOVDic.Add(cgt, new List<GazeTarget>());
                    gazeCGTWideFOVDic.Add(cgt, new List<GazeTarget>());
                }

                Dictionary<GazeTarget, float> gazeSelectTargetsNarrowFOVByDistance = new Dictionary<GazeTarget, float>();
                Dictionary<GazeTarget, float> gazeSelectTargetsWideFOVByAngle = new Dictionary<GazeTarget, float>();

                List<string> notHiddenAtomNames = SuperController.singleton.GetAtomUIDs();
                HashSet<FreeControllerV3> onlyShowControllers = new HashSet<FreeControllerV3>();

                foreach (Atom atom in SuperController.singleton.GetAtoms())
                {

                    //Identify if atom is Male or Female (or neither)
                    bool male = false;
                    bool female = false;
                    if (atom.type == "Person" && AtomUtils.IsMale(atom)) male = true;
                    else if (atom.type == "Person") female = true;

                    bool atomOn = atom.on || GazeTargetSettings.gazeSelectOffAtomsJSB.val;

                    if (atom.name != "CoreControl" && atom.name != "[CameraRig]" && atomOn)
                    {
                        //Identify if atom is of a Custom Gaze Type
                        List<CustomTargetGroupType> atomInCGTList = new List<CustomTargetGroupType>();
                        foreach (CustomTargetGroupType cgt in CustomTargetGroupSettings.customTargetGroupTypeList)
                        {
                            if (cgt.IsInScope(atom, male, female)) atomInCGTList.Add(cgt);
                        }

                        // Assess Rigidbodies as Gaze Targets
                        if (!atom.hidden || SuperController.singleton.showHiddenAtoms)
                        {
                            foreach (Rigidbody rb in atom.rigidbodies.Where(rb => UIAConsts._gazeRBs.Contains(rb.name)))
                            {
                                Vector3 rbPosition = rb.transform.position;
                                Transform playerHeadTransform = CameraTarget.centerTarget.transform;
                                Vector3 playerLookingVector = playerHeadTransform.forward;
                                Vector3 directionToTarget = rbPosition - playerHeadTransform.position;
                                float angle = Vector3.Angle(playerLookingVector, directionToTarget);
                                float distance = Vector3.Distance(rbPosition, playerHeadTransform.position);
                                GazeTarget gazeTarget = new GazeTarget();
                                gazeTarget.atomName = atom.name;
                                gazeTarget.nodeName = rb.name;
                                gazeTarget.angle = angle;
                                gazeTarget.distance = distance;
                                if (male) gazeTarget.isMale = true;
                                if (female) gazeTarget.isFemale = true;
                                if (angle <= UIAConsts._gazeFOVNarrow / 2f)
                                {
                                    gazeAtomTargetsNarrowFOVList.Add(gazeTarget);
                                    if (male)
                                    {
                                        gazeMaleTargetsNarrowFOVList.Add(gazeTarget);
                                        gazePersonTargetsNarrowFOVList.Add(gazeTarget);
                                    }
                                    else if (female)
                                    {
                                        gazeFemaleTargetsNarrowFOVList.Add(gazeTarget);
                                        gazePersonTargetsNarrowFOVList.Add(gazeTarget);
                                    }
                                    else gazeNonPersonTargetsNarrowFOVList.Add(gazeTarget);

                                    foreach (CustomTargetGroupType cgt in atomInCGTList) gazeCGTNarrowFOVDic[cgt].Add(gazeTarget);

                                }
                                if (angle <= UIAConsts._gazeFOVWide / 2f)
                                {
                                    gazeAtomTargetsWideFOVList.Add(gazeTarget);
                                    if (male)
                                    {
                                        gazeMaleTargetsWideFOVList.Add(gazeTarget);
                                        gazePersonTargetsWideFOVList.Add(gazeTarget);
                                    }
                                    else if (female)
                                    {
                                        gazeFemaleTargetsWideFOVList.Add(gazeTarget);
                                        gazePersonTargetsWideFOVList.Add(gazeTarget);
                                    }
                                    else gazeNonPersonTargetsWideFOVList.Add(gazeTarget);
                                    foreach (CustomTargetGroupType cgt in atomInCGTList) gazeCGTWideFOVDic[cgt].Add(gazeTarget);
                                }
                            }
                        }

                        foreach (FreeControllerV3 fc in atom.freeControllers)
                        {
                            // Assess FreeControllers to determine if they should be hidden or not
                            if (atom.type == "Person" && fc.name != "control" && AtomUtils.IsSelectableFreeController(fc.name, male))
                            {
                                if ((fc.currentPositionState != FreeControllerV3.PositionState.Off || fc.currentRotationState != FreeControllerV3.RotationState.Off) && UserPreferences.singleton.hideInactiveTargets)
                                {
                                    onlyShowControllers.Add(fc);
                                }
                            }
                            if (atom.type != "Person" && UserPreferences.singleton.hideInactiveTargets) onlyShowControllers.Add(fc);

                            //Assess Freecontrollers as Gaze Assisted Select nodes
                            if (AtomUtils.IsSelectableFreeController(fc.name, male) && (!UserPreferences.singleton.hideInactiveTargets || onlyShowControllers.Contains(fc) || atom.type != "Person" || fc.name == "control") && atom.on && notHiddenAtomNames.Contains(atom.name))
                            {
                                Vector3 fcPosition = fc.transform.position;
                                Transform playerHeadTransform = CameraTarget.centerTarget.transform;
                                Vector3 playerLookingVector = playerHeadTransform.forward;
                                Vector3 directionToTarget = fcPosition - playerHeadTransform.position;
                                float angle = Vector3.Angle(playerLookingVector, directionToTarget);
                                float distance = Vector3.Distance(fcPosition, playerHeadTransform.position);
                                GazeTarget gazeTarget = new GazeTarget();
                                gazeTarget.atomName = atom.name;
                                gazeTarget.nodeName = fc.name;
                                gazeTarget.angle = angle;
                                gazeTarget.distance = distance;
                                if (male) gazeTarget.isMale = true;
                                if (female) gazeTarget.isFemale = true;

                                if (angle <= UIAConsts._gazeFOVNarrow / 2f)
                                {
                                    gazeSelectTargetsNarrowFOVByDistance.Add(gazeTarget, distance);
                                }
                                else
                                {
                                    gazeSelectTargetsWideFOVByAngle.Add(gazeTarget, angle);
                                }
                            }

                        }

                    }
                }

                string atomName = GetClosestGazeTarget(gazeAtomTargetsNarrowFOVList, gazeAtomTargetsWideFOVList);
                if (atomName != "")
                {
                    if (lastViewedAtom != atomName) UIAPluginInterop.UpdateExtTargetsWithLastGazedAtAtom(atomName);
                    lastViewedAtom = atomName;

                    _lastViewedAtomInView = true;
                }
                else _lastViewedAtomInView = false;

                string personName = GetClosestGazeTarget(gazePersonTargetsNarrowFOVList, gazePersonTargetsWideFOVList);
                if (personName != "")
                {
                    if (lastViewedPerson != personName) UIAPluginInterop.UpdateExtTargetsWithLastGazedAtPerson(personName);
                    lastViewedPerson = personName;
                    _lastViewedPersonInView = true;
                }
                else _lastViewedPersonInView = false;

                string femaleName = GetClosestGazeTarget(gazeFemaleTargetsNarrowFOVList, gazeFemaleTargetsWideFOVList);
                if (femaleName != "")
                {
                    if (lastViewedFemale != femaleName) UIAPluginInterop.UpdateExtTargetsWithLastGazedAtFemale(femaleName);
                    lastViewedFemale = femaleName;
                    _lastViewedFemaleInView = true;
                    if (lastViewedMale == lastViewedFemale)
                    {
                        lastViewedMale = "";
                        _lastViewedMaleInView = false;
                    }
                }
                else _lastViewedFemaleInView = false;

                string maleName = GetClosestGazeTarget(gazeMaleTargetsNarrowFOVList, gazeMaleTargetsWideFOVList);
                if (maleName != "")
                {
                    if (lastViewedMale != maleName) UIAPluginInterop.UpdateExtTargetsWithLastGazedAtMale(maleName);
                    lastViewedMale = maleName;
                    _lastViewedMaleInView = true;
                    if (lastViewedFemale == lastViewedMale)
                    {
                        lastViewedFemale = "";
                        _lastViewedFemaleInView = false;
                    }
                }
                else _lastViewedMaleInView = false;

                string nonPersonAtomName = GetClosestGazeTarget(gazeNonPersonTargetsNarrowFOVList, gazeNonPersonTargetsWideFOVList);
                if (nonPersonAtomName != "")
                {
                    if (lastViewedNonPerson != nonPersonAtomName) UIAPluginInterop.UpdateExtTargetsWithLastGazedAtNonPerson(nonPersonAtomName);
                    lastViewedNonPerson = nonPersonAtomName;
                    _lastViewedNonPersonInView = true;
                }
                else _lastViewedNonPersonInView = false;


                foreach (CustomTargetGroupType cgt in CustomTargetGroupSettings.customTargetGroupTypeList)
                {
                    atomName = GetClosestGazeTarget(gazeCGTNarrowFOVDic[cgt], gazeCGTWideFOVDic[cgt]);
                    if (atomName != "") lastViewedCTGDic[cgt.cgtNameJSS.val] = atomName;
                    else if (lastViewedCTGDic[cgt.cgtNameJSS.val] != "")
                    {
                        Atom atom = SuperController.singleton.GetAtomByUid(lastViewedCTGDic[cgt.cgtNameJSS.val]);
                        bool male = false;
                        bool female = false;
                        if (atom.type == "Person" && atom.on && (AtomUtils.IsMale(atom))) male = true;
                        else if (atom.type == "Person" && atom.on) { female = true; }

                        if (!cgt.IsInScope(atom, male, female)) lastViewedCTGDic[cgt.cgtNameJSS.val] = "";
                    }
                }

                GameControlUI.gridsDisplay._orderedGazeAssistSelectionTargets.Clear();

                List<KeyValuePair<GazeTarget, float>> sortedListKVPs = new List<KeyValuePair<GazeTarget, float>>(gazeSelectTargetsNarrowFOVByDistance);
                sortedListKVPs.Sort(
                    delegate (KeyValuePair<GazeTarget, float> firstPair,
                    KeyValuePair<GazeTarget, float> nextPair)
                    {
                        return firstPair.Value.CompareTo(nextPair.Value);
                    }
                );
                foreach (KeyValuePair<GazeTarget, float> kvp in sortedListKVPs) GameControlUI.gridsDisplay._orderedGazeAssistSelectionTargets.Add(kvp.Key);

                sortedListKVPs = new List<KeyValuePair<GazeTarget, float>>(gazeSelectTargetsWideFOVByAngle);
                sortedListKVPs.Sort(
                    delegate (KeyValuePair<GazeTarget, float> firstPair,
                    KeyValuePair<GazeTarget, float> nextPair)
                    {
                        return firstPair.Value.CompareTo(nextPair.Value);
                    }
                );
                foreach (KeyValuePair<GazeTarget, float> kvp in sortedListKVPs) GameControlUI.gridsDisplay._orderedGazeAssistSelectionTargets.Add(kvp.Key);

            }

        }
        public static float GetXYDistanceToPinButton(Vector3 worldSpacePoint, float zThreshold)
        {
            float distance = 100000f;

            RectTransform rt = GridsControlDisplay._mainPinButton.transform.GetComponent<RectTransform>();
            Vector3 localSpacePoint = rt.InverseTransformPoint(worldSpacePoint);

            if (Mathf.Abs(localSpacePoint.z) < zThreshold) distance = GeometryUtils.DistancePointToRectangle(new Vector2(localSpacePoint.x, localSpacePoint.y), rt.rect);

            return (distance);
        }

        public static void StopAtomVRMove()
        {
            Atom atom = SuperController.singleton.GetAtomByUid(_atomVRMoveAtomName);
            _atomVRMoveActive = false;
            GameControlUI._leftHLeapControl._pinchVRMoveActived = false;
            GameControlUI._rightHLeapControl._pinchVRMoveActived = false;
            GameControlUI._leftHLeapControl._pinchVRMoveDeActived = false;
            GameControlUI._rightHLeapControl._pinchVRMoveDeActived = false;
            SuperController.singleton.helpHUDText.text = "";
            _atomVRMoveLeapActivated = false;
            if (atom != null) atom.tempFreezePhysics = false;
        }
        public static void UpdateAtomMove()
        {
            Transform vrMoveHandTransform = null;
            Atom atom = SuperController.singleton.GetAtomByUid(_atomVRMoveAtomName);
            if (_atomVRMoveControllerLorR == LeftRight.left) vrMoveHandTransform = SuperController.singleton.leftHand;
            else if (_atomVRMoveControllerLorR == LeftRight.right) vrMoveHandTransform = SuperController.singleton.rightHand;

            if (atom != null && vrMoveHandTransform != null)
            {
                bool buttonGrabActived = false;

                if (_atomVRMoveControllerLorR == LeftRight.left && (SuperController.singleton.GetLeftGrab() || GameControlUI._leftHLeapControl._pinchVRMoveActived)) buttonGrabActived = true;
                if (_atomVRMoveControllerLorR == LeftRight.right && (SuperController.singleton.GetRightGrab() || GameControlUI._rightHLeapControl._pinchVRMoveActived)) buttonGrabActived = true;
                GameControlUI._leftHLeapControl._pinchVRMoveActived = false;
                GameControlUI._rightHLeapControl._pinchVRMoveActived = false;

                if (buttonGrabActived)
                {
                    _atomVRMovePaused = false;
                    _atomVRMoveStartTime = Time.time;

                    _atomVRMoveControllerLastPosition = vrMoveHandTransform.position;
                    _atomVRMoveControllerLastRotation = vrMoveHandTransform.rotation;
                }
                bool buttonGrabDeactived = false;
                if (_atomVRMoveControllerLorR == LeftRight.left && (SuperController.singleton.GetLeftGrabRelease() || GameControlUI._leftHLeapControl._pinchVRMoveDeActived)) buttonGrabDeactived = true;
                if (_atomVRMoveControllerLorR == LeftRight.right && (SuperController.singleton.GetRightGrabRelease() || GameControlUI._rightHLeapControl._pinchVRMoveDeActived)) buttonGrabDeactived = true;
                GameControlUI._leftHLeapControl._pinchVRMoveDeActived = false;
                GameControlUI._rightHLeapControl._pinchVRMoveDeActived = false;
                if (buttonGrabDeactived)
                {
                    _atomVRMovePaused = true;
                    float timeSinceMoveStarted = Time.time - _atomVRMoveStartTime;
                    if (timeSinceMoveStarted < 0.5f) StopAtomVRMove();
                    _atomVRMoveStartTime = 0f;
                }

                if (!_atomVRMovePaused && _atomVRMoveActive)
                {
                    Vector3 direction = _atomVRMoveControllerLastPosition - vrMoveHandTransform.position;

                    float angleChange = Quaternion.Angle(_atomVRMoveControllerLastRotation, vrMoveHandTransform.rotation);

                    if (direction.magnitude > 0.06f)
                    {
                        Vector3 newPosition = new Vector3();
                        Vector3 currentPosition = atom.mainController.transform.position;
                        direction = direction.normalized * Mathf.Clamp(direction.magnitude - 0.06f, 0f, 0.5f);
                        newPosition = currentPosition + (direction * ((0f - Time.deltaTime) * 10f));
                        if (_currentVRMovelockedPositionX) newPosition.x = currentPosition.x;
                        if (_currentVRMovelockedPositionY) newPosition.y = currentPosition.y;
                        if (_currentVRMovelockedPositionZ) newPosition.z = currentPosition.z;
                        atom.mainController.transform.position = newPosition;
                    }
                    else if (Mathf.Abs(angleChange) > 10f)
                    {
                        float rotationMultiplier = Time.deltaTime * 4.5f;

                        Quaternion angleDifference = vrMoveHandTransform.rotation * Quaternion.Inverse(_atomVRMoveControllerLastRotation);
                        Vector3 angleDifferenceVector = new Vector3((angleDifference.eulerAngles.x), (angleDifference.eulerAngles.y), (angleDifference.eulerAngles.z));

                        if (angleDifferenceVector.y > 180f) angleDifferenceVector.y = angleDifferenceVector.y - 360f;
                        if (angleDifferenceVector.x > 180f) angleDifferenceVector.x = angleDifferenceVector.x - 360f;
                        if (angleDifferenceVector.z > 180f) angleDifferenceVector.z = angleDifferenceVector.z - 360f;

                        angleDifferenceVector = new Vector3((angleDifferenceVector.x * rotationMultiplier), (angleDifferenceVector.y * rotationMultiplier), (angleDifferenceVector.z * rotationMultiplier));

                        if (_currentVRMovelockedRotationX) angleDifferenceVector.x = 0f;
                        if (_currentVRMovelockedRotationY) angleDifferenceVector.y = 0f;
                        if (_currentVRMovelockedRotationZ) angleDifferenceVector.z = 0f;

                        Quaternion lockedRotationDifference = Quaternion.Euler(angleDifferenceVector.x, angleDifferenceVector.y, angleDifferenceVector.z);

                        atom.mainController.transform.rotation *= lockedRotationDifference;
                    }
                }
            }
        }

    }

    public class GazeTarget
    {
        public string atomName;
        public string nodeName;
        public float angle;
        public float distance;
        public bool isMale = false;
        public bool isFemale = false;
    }
    public class NearestUIButton
    {
 //       private string _nearestUIButtonType;
        private int nearestUIButtonType;
        private int _buttonRef;
        private UIAButtonGrid _buttonGrid;
        private float _buttonDistance;
        private float _planeDistance;
        private UIDynamicButton _uiButton;
        private UIDynamicToggle _uiToggle;
        private bool _triggerActivated = false;

        public NearestUIButton()
        {
            try
            {
                nearestUIButtonType = NearestUIButtonType.none;
                _uiButton = null;
                _buttonDistance = -1f;
            }
            catch (Exception e) { SuperController.LogError("Exception caught: " + e); }
        }

        public void ClearButtonDistance()
        {
            nearestUIButtonType = NearestUIButtonType.none;
            if (_uiButton!=null && _buttonRef == -1)
            {
                _uiButton.textColor = Color.black;
                if (_uiButton == GridsControlDisplay.externalProvidersButton) _uiButton.buttonColor = Color.yellow;
                else _uiButton.buttonColor = Color.grey;
                if (GameControlUI.gameControlDisplayMode == GameControlDisplayModes.externalButtonProviders && GameControlUI.gridsActivated) GridsDisplay.uiExternalOptionSelector.RefreshButtonColors(_uiButton);
            }
            if (_uiToggle!=null && _buttonRef == -1)
            {
                _uiToggle.textColor = Color.black;
                _uiToggle.backgroundColor = Color.grey;
            }
            _uiButton = null;
            _uiToggle = null;
            _buttonDistance = -1f;
            _planeDistance = -1f;
        }
        public UIDynamicButton GetNearestUIButton()
        {
            return (_uiButton);
        }
        private void SetButtonValues(UIAButtonGrid bg, int buttonRef, float buttonDistance, float planeDistance, UIDynamicButton button)
        {
            _buttonRef = buttonRef;
            _buttonGrid = bg;
            _buttonDistance = buttonDistance;
            _uiButton = button;
            _uiToggle = null;
            _planeDistance = planeDistance;
        }
        private void SetToggleValues(UIAButtonGrid bg, int buttonRef, float buttonDistance, float planeDistance, UIDynamicToggle toggle)
        {
            _buttonRef = buttonRef;
            _buttonGrid = bg;
            _buttonDistance = buttonDistance;
            _uiButton = null;
            _uiToggle = toggle;
            _planeDistance = planeDistance;
        }

        public void SetButtonDistance(UIAButtonGrid bg, int buttonRef, Vector3 worldSpacePoint, UIDynamicButton button)
        {
            if (_buttonDistance != 0f)
            {
                RectTransform rt = button.transform.GetComponent<RectTransform>();
                Vector3 localSpacePoint = rt.InverseTransformPoint(worldSpacePoint);

                float buttonDistance = GeometryUtils.DistancePointToRectangle(new Vector2(localSpacePoint.x, localSpacePoint.y), rt.rect);
                if (nearestUIButtonType == NearestUIButtonType.none || buttonDistance < _buttonDistance)
                {
                    nearestUIButtonType = NearestUIButtonType.grid;
                    if (bg==null) nearestUIButtonType = NearestUIButtonType.nonGrid;
                    SetButtonValues(bg, buttonRef, buttonDistance, Mathf.Abs(localSpacePoint.z), button);
                }
            }

        }
        public void SetButtonDistance(Vector3 worldSpacePoint, UIDynamicButton button)
        {
            SetButtonDistance(null, -1, worldSpacePoint, button);
        }

        public void SetButtonDistance(UIAButtonGrid bg, int buttonRef, Ray ray, UIDynamicButton button)
        {
            if (_buttonDistance != 0f)
            {
                float distance = GeometryUtils.GetButtonDistance(button, ray);
                if (nearestUIButtonType == NearestUIButtonType.none || distance < _buttonDistance)
                {
                    nearestUIButtonType = NearestUIButtonType.grid;
                    if (bg == null) nearestUIButtonType = NearestUIButtonType.nonGrid;
                    SetButtonValues(bg, buttonRef, distance, -1f, button);
                }
            }
        }
        public void SetButtonDistance(Ray ray, UIDynamicButton button)
        {
            SetButtonDistance(null, -1, ray, button);
        }
        public void SetToggleDistance(UIAButtonGrid bg, int buttonRef, Vector3 worldSpacePoint, UIDynamicToggle toggle)
        {
            if (_buttonDistance != 0f)
            {
                RectTransform rt = toggle.transform.GetComponent<RectTransform>();

                Vector3 localSpacePoint = rt.InverseTransformPoint(worldSpacePoint);

                float toggleDistance = GeometryUtils.DistancePointToRectangle(new Vector2(localSpacePoint.x, localSpacePoint.y), rt.rect);

                if (nearestUIButtonType == NearestUIButtonType.none || toggleDistance < _buttonDistance)
                {
                    nearestUIButtonType = NearestUIButtonType.grid;
                    if (bg == null) nearestUIButtonType = NearestUIButtonType.nonGrid;
                    SetToggleValues(bg, buttonRef, toggleDistance, Mathf.Abs(localSpacePoint.z), toggle);
                }
            }
        }
        public void SetToggleDistance(Vector3 worldSpacePoint, UIDynamicToggle toggle)
        {
            SetToggleDistance(null, -1, worldSpacePoint, toggle);
        }

        public void SetToggleDistance(UIAButtonGrid bg, int buttonRef, Ray ray, UIDynamicToggle toggle)
        {
            if (_buttonDistance != 0f)
            {
                float distance = GeometryUtils.GetToggleDistance(toggle, ray);
                if (nearestUIButtonType == NearestUIButtonType.none || distance < _buttonDistance)
                {
                    nearestUIButtonType = NearestUIButtonType.grid;
                    if (bg == null) nearestUIButtonType = NearestUIButtonType.nonGrid;
                    SetToggleValues(bg, buttonRef, distance, -1f, toggle);
                }
            }
        }
        public void SetToggleDistance(Ray ray, UIDynamicToggle toggle)
        {
            SetToggleDistance(null, -1, ray, toggle);
        }

        public bool ConfirmClosestButtonOrToggle(Ray ray)
        {
            bool isZeroDistance = false;
            if (_uiButton != null)
            {
                float buttonDistance = GeometryUtils.GetButtonDistance(_uiButton, ray);
                if (buttonDistance == 0f) isZeroDistance = true;
            }
            else if (_uiToggle != null)
            {
                float toggleDistance = GeometryUtils.GetToggleDistance(_uiToggle, ray);
                if (toggleDistance == 0f) isZeroDistance = true;
            }

            return (isZeroDistance);
        }
        public bool ConfirmClosestButtonOrToggle(Vector3 worldSpacePoint)
        {
            bool isZeroDistance = false;
            if (_uiButton != null)
            {
                RectTransform rt = _uiButton.transform.GetComponent<RectTransform>();
                Vector3 localSpacePoint = rt.InverseTransformPoint(worldSpacePoint);

                float buttonDistance = GeometryUtils.DistancePointToRectangle(new Vector2(localSpacePoint.x, localSpacePoint.y), rt.rect);
                if (buttonDistance == 0f)
                {
                    isZeroDistance = true;
                    _planeDistance = Mathf.Abs(localSpacePoint.z);
                }
            }
            else if (_uiToggle != null)
            {
                RectTransform rt = _uiToggle.transform.GetComponent<RectTransform>();

                Vector3 localSpacePoint = rt.InverseTransformPoint(worldSpacePoint);

                float toggleDistance = GeometryUtils.DistancePointToRectangle(new Vector2(localSpacePoint.x, localSpacePoint.y), rt.rect);
                if (toggleDistance == 0f)
                {
                    isZeroDistance = true;
                    _planeDistance = Mathf.Abs(localSpacePoint.z);
                }
            }

            return (isZeroDistance);
        }

        public float GetDistance()
        {
            return (_buttonDistance);
        }
        public void PreActivateButton(float threshold = 1000f, float planeThreshold = 1000f, float planeDeTriggerThreshold = -1f)
        {
            HSVColor gazeButtonHSVColor = VRSettings.gazeSelectButtonColorJSC.val;
            Color gazeButtonColor = Color.HSVToRGB(gazeButtonHSVColor.H, gazeButtonHSVColor.S, gazeButtonHSVColor.V);

            if (_planeDistance >= planeDeTriggerThreshold) _triggerActivated = false;

            if (!_triggerActivated && _planeDistance <= planeThreshold && _buttonDistance <= threshold)
            {
                if (_uiButton != null) _uiButton.buttonColor = gazeButtonColor;
                else if (_uiToggle != null) _uiToggle.backgroundColor = gazeButtonColor;
            }

        }
        public void ActivateButton(float threshold = 1000f, float planeThreshold = 1000f, bool triggerResetRequired = false, int leapHand = LeftRight.left)
        {
            if (leapHand == LeftRight.left && GameControlUI._leftHLeapControl._pinMoveModeActive) return;
            if (leapHand == LeftRight.right && GameControlUI._rightHLeapControl._pinMoveModeActive) return;
            if (nearestUIButtonType != NearestUIButtonType.none && _buttonDistance <= threshold && _planeDistance <= planeThreshold && (!triggerResetRequired || !_triggerActivated))
            {
                switch (nearestUIButtonType)
                {
                    case NearestUIButtonType.grid:
                        SingleGridDisplay.ButtonActivated(_buttonRef, _buttonGrid, leapHand, true);
                        _triggerActivated = true;
                        break;
                    case NearestUIButtonType.nonGrid:
                        if (_uiButton != null)
                        {
                            var pointer = new PointerEventData(EventSystem.current);

                            ExecuteEvents.Execute(_uiButton.button.gameObject, pointer, ExecuteEvents.pointerDownHandler);
                            ExecuteEvents.Execute(_uiButton.button.gameObject, pointer, ExecuteEvents.pointerUpHandler);
                            ExecuteEvents.Execute(_uiButton.button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
                        }
                        if (_uiToggle != null) _uiToggle.toggle.isOn = !_uiToggle.toggle.isOn;
                        _triggerActivated = true;
                        break;

                }
            }
        }

    }


    public class ActiveClothingList
    {
        private static Dictionary<Atom, HashSet<JSONStorableBool>> clothingItemJSBsByAtom = new Dictionary<Atom, HashSet<JSONStorableBool>>();

        public static Dictionary<string, ActiveClothingList> atomActiveClothingDictionary = new Dictionary<string, ActiveClothingList>();

        private static Dictionary<Atom, bool> refreshACLByAtom = new Dictionary<Atom, bool>();

        private static Dictionary<Atom, DAZCharacterSelector> DAZCharSelectorsByAtom = new Dictionary<Atom, DAZCharacterSelector>();
        private static Dictionary<Atom, DAZCharacterSelector.Gender> genderByAtom = new Dictionary<Atom, DAZCharacterSelector.Gender>();


        public static void OnAtomAdded(Atom atom)
        {
            if (atom.type != "Person") return;

            JSONStorable geometryReceiver = atom.GetStorableByID("geometry");
            if (DAZCharSelectorsByAtom.ContainsKey(atom)) DAZCharSelectorsByAtom.Remove(atom);
            if (genderByAtom.ContainsKey(atom)) genderByAtom.Remove(atom);
            DAZCharSelectorsByAtom.Add(atom, geometryReceiver as  DAZCharacterSelector);
            genderByAtom.Add(atom, (geometryReceiver as DAZCharacterSelector).gender);

            RegisterClothingItemJSBCallbacks(atom);

            if (!SuperController.singleton.isLoading) UIAGlobals.mvrScript.StartCoroutine(RefreshACL(atom));
        }

        public static void OnAtomNameUpdate(string oldName, string newName)
        {
            if (atomActiveClothingDictionary.ContainsKey(oldName))
            {
                atomActiveClothingDictionary.Add(newName, atomActiveClothingDictionary[oldName]);
                atomActiveClothingDictionary.Remove(oldName);
            }
        }

        public static void OnAtomRemoved(Atom atom)
        {
            if (atom.type != "Person") return;

            if (DAZCharSelectorsByAtom.ContainsKey(atom)) DAZCharSelectorsByAtom.Remove(atom);
            if (genderByAtom.ContainsKey(atom)) genderByAtom.Remove(atom);

            UnregisterClothingItemJSBCallbacks(atom);         

            if (atomActiveClothingDictionary.ContainsKey(atom.name)) atomActiveClothingDictionary.Remove(atom.name);

            refreshACLByAtom.Remove(atom);

        }

        public static void Update()
        {
            foreach(var dcsByAtomKVP in DAZCharSelectorsByAtom)
            {
                if (dcsByAtomKVP.Value.gender != genderByAtom[dcsByAtomKVP.Key])
                {
                    GenderChange(dcsByAtomKVP.Key);
                    genderByAtom[dcsByAtomKVP.Key] = dcsByAtomKVP.Value.gender;
                }
            }
        }
        public static void RegisterClothingItemJSBCallbacks(Atom atom)
        {
            if (clothingItemJSBsByAtom.ContainsKey(atom)) clothingItemJSBsByAtom.Remove(atom);

            JSONStorable geometryReceiver = atom.GetStorableByID("geometry");
            var clothingItemJSBs = new HashSet<JSONStorableBool>();

            foreach (var jsbName in geometryReceiver.GetBoolParamNames())
            {
                if (jsbName.StartsWith("clothing:"))
                {
                    var clothingItemJSB = geometryReceiver.GetBoolJSONParam(jsbName);

                    clothingItemJSB.setJSONCallbackFunction += ClothingItemJSBCallback;
                    clothingItemJSBs.Add(clothingItemJSB);

                }
            }

            clothingItemJSBsByAtom.Add(atom, clothingItemJSBs);
        }

        public static void UnregisterClothingItemJSBCallbacks(Atom atom)
        {
            if (clothingItemJSBsByAtom.ContainsKey(atom))
            {
                foreach (var clothingItemJSB in clothingItemJSBsByAtom[atom]) clothingItemJSB.setJSONCallbackFunction -= ClothingItemJSBCallback;
                clothingItemJSBsByAtom.Remove(atom);
            }
        }

        public static void ClothingItemJSBCallback(JSONStorableBool jsb)
        {
            if (jsb==null || jsb.storable==null || jsb.storable.containingAtom==null) return;
            Atom atom = jsb.storable.containingAtom;

            if (!SuperController.singleton.isLoading) UIAGlobals.mvrScript.StartCoroutine(RefreshACL(atom));
        }

        public static void GenderChange(Atom atom)
        {
            UnregisterClothingItemJSBCallbacks(atom);
            RegisterClothingItemJSBCallbacks(atom);

            if (!SuperController.singleton.isLoading) UIAGlobals.mvrScript.StartCoroutine(RefreshACL(atom));
        }

        private static void CreateACL(Atom atom)
        {
            var acl = new ActiveClothingList();
            acl.UpdateActiveClothing(atom);
            atomActiveClothingDictionary.Add(atom.name, acl);
        }

        public static void ApplyHA(Atom atom)
        {
            HeelAdjustTool.ResetAllSavedAtomRotationStates();
            if (HeelAdjustTool.heelAdjustActiveJSB.val && UIAGlobals.isPrimaryPlugin && !atom.isPhysicsFrozen && !SuperController.singleton.isLoading) HeelAdjustTool.LoadFootPosesForClothing(atom, atomActiveClothingDictionary[atom.name]._activeClothingHAFileNames);
        }

        private static void ApplyHAMocap(Atom atom, bool applyRotations=true)
        {
            if (HeelAdjustTool.IsMocapHeelAdjustAvailable(atom)) HeelAdjustTool.HeelAdjustMocap(atom, applyRotations);
         }



        public static IEnumerator RefreshACL(Atom atom, bool applyHAMocapRotations = true)
        {
            if (!refreshACLByAtom.ContainsKey(atom)) refreshACLByAtom.Add(atom, true);
            else refreshACLByAtom[atom] = true;

            yield return new WaitForSeconds(0f);

            if (refreshACLByAtom.ContainsKey(atom) && refreshACLByAtom[atom])
            {
                if (!atomActiveClothingDictionary.ContainsKey(atom.name)) CreateACL(atom);
                atomActiveClothingDictionary[atom.name].UpdateActiveClothing(atom);

                ApplyHA(atom);
                if (HeelAdjustTool.heelAdjustMocapJSB.val) ApplyHAMocap(atom, applyHAMocapRotations);

                refreshACLByAtom[atom] = false;
            }               
        }


        public List<string> _activeClothingHAFileNames;
        public List<DAZClothingItem> _activeClothingDCIs { get; set; }
        public Dictionary<DAZClothingItem, List<string>> _activeClothingTags;

        public Dictionary<DAZClothingItem, string> _activeClothingDisplayNames;
        public Dictionary<DAZClothingItem, ClothSimControl> _activeClothingCSC;
        private Dictionary<DAZClothingItem, bool> _activeClothingSelected { get; set; }
        public Dictionary<DAZClothingItem, string> _activeClothingHAFileNameByDCI;
        private Dictionary<DAZClothingItem, string> _activeClothingBAAliasByDCI { get; set; }

        //        public int selectedCount { get; private set; } = 0;

        public Dictionary<DAZClothingItem, bool> GetFullActionClothingSelected()
        {
            return _activeClothingSelected;
        }
        
        public ActiveClothingList()
        {
            try
            {
                _activeClothingHAFileNames = new List<string>();
                _activeClothingTags = new Dictionary<DAZClothingItem, List<string>>();
                _activeClothingDCIs = new List<DAZClothingItem>();
                _activeClothingDisplayNames = new Dictionary<DAZClothingItem, string>();
                _activeClothingCSC = new Dictionary<DAZClothingItem, ClothSimControl>();
                _activeClothingSelected = new Dictionary<DAZClothingItem, bool>();
                _activeClothingHAFileNameByDCI = new Dictionary<DAZClothingItem, string>();
                _activeClothingBAAliasByDCI = new Dictionary<DAZClothingItem, string>();
            }
            catch (Exception e) { SuperController.LogError("Exception caught: " + e); }
        }

        public string GetDisplayNameWithAvailableBAAlias(DAZClothingItem item)
        {
            if (!_activeClothingBAAliasByDCI.ContainsKey(item) || _activeClothingBAAliasByDCI[item]==null || _activeClothingBAAliasByDCI[item] == "") return _activeClothingDisplayNames[item];
            return _activeClothingBAAliasByDCI[item];
        }
        public void RefreshBAAliases(Action callback)
        {
            _activeClothingBAAliasByDCI.Clear();

            if (_activeClothingDCIs.Count == 0)
            {
                callback();
                return;
            }

            foreach (var dci in _activeClothingDCIs)
            {
                if (BAInterop.isGetResourceAliasAvailable) _activeClothingBAAliasByDCI.Add(dci, null);
                else _activeClothingBAAliasByDCI.Add(dci, "");
            }

            if (!BAInterop.isGetResourceAliasAvailable) callback();
            else
            {
                foreach (var dci in _activeClothingDCIs)
                {
                    BAInterop.GetResourceAlias(dci.dynamicRuntimeLoadPath, delegate (string aliasName)
                    {
                        _activeClothingBAAliasByDCI[dci] = aliasName;
                        if (!_activeClothingBAAliasByDCI.ContainsValue(null)) callback();
                    }, delegate(string failureMessage)
                    {
                        _activeClothingBAAliasByDCI[dci] = "";
                        if (!_activeClothingBAAliasByDCI.ContainsValue(null)) callback();
                    }, delegate (string exceptionMessage)
                    {
                        _activeClothingBAAliasByDCI[dci] = "";
                        if (!_activeClothingBAAliasByDCI.ContainsValue(null)) callback();
                    });
                }
            }          
        }

        public Dictionary<DAZClothingItem, bool> GetActiveClothingSelected(int realClothingFilterType = RealClothingFilter.both)
        {
            if (realClothingFilterType == RealClothingFilter.both || !UIAGlobals.isRealClothingAvailable) return new Dictionary<DAZClothingItem, bool>(_activeClothingSelected);
#if VAM_GT_1_21
            if (realClothingFilterType == RealClothingFilter.notReal) return new Dictionary<DAZClothingItem, bool>(_activeClothingSelected.Where(x=>!x.Key.isRealItem).ToDictionary(x => x.Key, x=> x.Value));
            if (realClothingFilterType == RealClothingFilter.real) return new Dictionary<DAZClothingItem, bool>(_activeClothingSelected.Where(x => x.Key.isRealItem).ToDictionary(x => x.Key, x => x.Value));
#endif
            return null;
        }

        public int GetSelectedCount(int realClothingFilterType = RealClothingFilter.both)
        {
            return GetActiveClothingSelected(realClothingFilterType).Where(x=>x.Value).Count();
        }

        public void UpdateSelectedDCIState(DAZClothingItem dci, bool selectedState)
        {
            if (_activeClothingSelected.ContainsKey(dci))
            {
                if (_activeClothingSelected[dci] != selectedState) _activeClothingSelected[dci] = selectedState;
            }
        }
        public void ToggleSelectedDCIState(DAZClothingItem dci)
        {

            if (_activeClothingSelected.ContainsKey(dci))
            {
                _activeClothingSelected[dci] = !_activeClothingSelected[dci];
            }
        }

        public bool IsAllDCISelected(int realClothingFilterType = RealClothingFilter.both)
        {
            if (GetSelectedCount(realClothingFilterType) == GetActiveClothingSelected(realClothingFilterType).Count) return true;
            return false;
        }

        public bool IsAnySelectDCISimEnabled(int realClothingFilterType = RealClothingFilter.both)
        {
            var filteredActiveClothingSelected = GetActiveClothingSelected(realClothingFilterType);
            foreach (var dciKVP in _activeClothingCSC)
            {
                if (filteredActiveClothingSelected.ContainsKey(dciKVP.Key) && _activeClothingSelected[dciKVP.Key] && dciKVP.Value.isActiveAndEnabled && dciKVP.Value.simEnabledJSON.val ) return true;
            }
            return false;
        }

        public bool IsAnySelectDCINotUndressing(int realClothingFilterType = RealClothingFilter.both)
        {
            var filteredActiveClothingSelected = GetActiveClothingSelected(realClothingFilterType);
            foreach (var dciKVP in _activeClothingCSC)
            {
                var csc = dciKVP.Value;
                if (filteredActiveClothingSelected.ContainsKey(dciKVP.Key) && _activeClothingSelected[dciKVP.Key] && csc.isActiveAndEnabled && csc.simEnabledJSON.val && !csc.clothSettings.BreakEnabled) return true;
            }
            return false;
        }

        public bool IsAllSelectedDCIWorn(int realClothingFilterType = RealClothingFilter.both)
        {
            foreach (var activeClothingKVP in GetActiveClothingSelected(realClothingFilterType))
            {
                if (activeClothingKVP.Value)
                {
                    if (!activeClothingKVP.Key.isActiveAndEnabled) return false;
                }
            }
            return true;
        }

        public bool IsAllDCIWorn(int realClothingFilterType = RealClothingFilter.both)
        {
            foreach (var activeClothingDCI in GetActiveClothingSelected(realClothingFilterType).Keys.ToList())
            {
                if (!activeClothingDCI.isActiveAndEnabled) return false;
            }
            return true;
        }


        public void ToggleAllSelectedDCIStates(int realClothingFilterType)
        {
            bool targetSelectedState = !IsAllDCISelected(realClothingFilterType);
            foreach (var activeClothingItem in GetActiveClothingSelected(realClothingFilterType).Keys.ToList())
            {
                UpdateSelectedDCIState(activeClothingItem, targetSelectedState);
            }

        }


        public void ResetSimAllSelected(int realClothingFilterType)
        {
            foreach (DAZClothingItem dci in GetActiveClothingSelected(realClothingFilterType).Keys.ToList())
            {
                if (_activeClothingSelected.ContainsKey(dci) && _activeClothingSelected[dci] && dci.isActiveAndEnabled && _activeClothingCSC.ContainsKey(dci))
                {
                    ClothSimControl csc = _activeClothingCSC[dci];
                    csc.Reset();
                }
            }
        }

        public void ToggleUndressAllSelected(int realClothingFilterType)
        {
            
            bool targetState = IsAnySelectDCINotUndressing(realClothingFilterType);

            foreach (DAZClothingItem dci in GetActiveClothingSelected(realClothingFilterType).Keys.ToList())
            {
                
                if (_activeClothingSelected.ContainsKey(dci) && _activeClothingSelected[dci] && dci.isActiveAndEnabled && _activeClothingCSC.ContainsKey(dci))
                {
                    ClothSimControl csc = _activeClothingCSC[dci];
                    csc.clothSettings.BreakEnabled = targetState;
                }

            }
        }

        public void ToggleRemoveAllSelected(Atom targetAtom, int realClothingFilterType)
        {
            bool targetState = !IsAllSelectedDCIWorn(realClothingFilterType);

            JSONStorable receiver = targetAtom.GetStorableByID("geometry");

            foreach (DAZClothingItem dci in GetActiveClothingSelected(realClothingFilterType).Keys.ToList())
            {
                if (_activeClothingSelected.ContainsKey(dci) && _activeClothingSelected[dci])
                {
                    JSONStorableBool active = receiver.GetBoolJSONParam("clothing:" + dci.uid);
                    active.val = targetState;
                }


            }
        }

        public bool GetSelectedDCIState(DAZClothingItem dci)
        {
            bool state = false;
            if (_activeClothingSelected.ContainsKey(dci))
            {
                state = _activeClothingSelected[dci];
            }
            return (state);
        }
        

        private string StripNonAlphaNum(string s)
        {
            return Regex.Replace(s, @"[^A-Za-z0-9]+", "");
        }
        private string GetItemNameFromClothingUID(string uid)
        {
            string itemName = uid;
            if (uid.Contains("/"))
            {
                itemName = uid.Substring(uid.LastIndexOf("/") + 1);
                if (uid.EndsWith(".vam"))
                {
                    itemName = itemName.Substring(0, itemName.Length - 4);
                }
            }
            return (itemName);
        }

        private void UpdateActiveClothing(Atom atom)
        {
            UpdateActiveClothing(atom,AtomUtils.IsMale(atom));
        }
        private void UpdateActiveClothing(Atom atom, bool isMale)
        {
            _activeClothingHAFileNames.Clear();
            _activeClothingTags.Clear();
            _activeClothingDCIs.Clear();
            _activeClothingDisplayNames.Clear();
            _activeClothingCSC.Clear();
            _activeClothingSelected.Clear();
            _activeClothingHAFileNameByDCI.Clear();
            string geometryTransformPath = "rescale2/geometry/FemaleClothes";
            if (isMale) geometryTransformPath = "rescale2/geometry/MaleClothes";


            Transform clothingGeometryTransform = atom.gameObject.transform.Find(geometryTransformPath);
            if (clothingGeometryTransform != null)
            {
                foreach (DAZClothingItem dci in atom.GetComponentsInChildren<DAZClothingItem>())
                {
                    ClothSimControl csc = dci.GetComponentInChildren<ClothSimControl>();
                    if (csc != null) _activeClothingCSC.Add(dci, csc);

                    _activeClothingDCIs.Add(dci);

                    string[] tags = dci.tagsArray;
                    if (tags != null && tags.Length > 0)
                    {
                        List<string> newTagList = tags.ToList();
                        _activeClothingTags.Add(dci, newTagList);
                    }
                    string itemName = GetItemNameFromClothingUID(dci.uid);
                    string haClothingItemName = StripNonAlphaNum(dci.creatorName) + "-" + StripNonAlphaNum(itemName);
                    _activeClothingHAFileNames.Add(haClothingItemName);
                    _activeClothingHAFileNameByDCI.Add(dci, haClothingItemName);

                    _activeClothingDisplayNames.Add(dci, itemName + " (" + dci.creatorName + ")");
                }

            }
        }

    }

}
