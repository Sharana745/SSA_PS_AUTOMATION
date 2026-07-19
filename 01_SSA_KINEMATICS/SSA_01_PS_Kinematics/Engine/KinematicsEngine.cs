using SSA_01_PS_Kinematics.Models;
using SSA_01_PS_Kinematics.Services;
using System;
using System.Collections;
using System.IO;
using Tecnomatix.Engineering;
using Tecnomatix.Engineering.DataTypes;

namespace SSA_01_PS_Kinematics.Engine
{
    public static class KinematicsEngine
    {
        private const string JointName = "J1";

        public static void Run(TxComponent component)
        {
            if (component == null)
                throw new Exception("Component is null.");

            if (!component.IsOpenForModeling)
                component.SetModelingScope();

            bool isPin = false;

            TxObjectList link1Objects = new TxObjectList();
            TxObjectList link2Objects = new TxObjectList();
            TxObjectList closedObjects = new TxObjectList();
            TxObjectList openObjects = new TxObjectList();

            ITxLocatableObject axis1 = null;
            ITxLocatableObject axis2 = null;

            foreach (ITxObject obj in component.GetAllDescendants(
                        new TxTypeFilter(typeof(ITxObject))))
            {
                string name = obj.Name ?? string.Empty;

                Logger.Info("OBJECT = " + name);

                if (Has(name, "axis1"))
                {
                    axis1 = obj as ITxLocatableObject;
                    continue;
                }

                if (Has(name, "axis2"))
                {
                    axis2 = obj as ITxLocatableObject;
                    continue;
                }

                if (!(obj is ITxDisplayableObject))
                    continue;

                // Open-position reference geometry must be checked first.
                if (IsOpenPosition(name))
                {
                    openObjects.Add(obj);

                    if (IsPinMovingPart(name))
                        isPin = true;

                    continue;
                }

                // Closed / extended moving geometry.
                if (IsClosedPosition(name))
                {
                    link2Objects.Add(obj);
                    closedObjects.Add(obj);

                    if (IsPinMovingPart(name))
                        isPin = true;

                    continue;
                }

                // Everything else belongs to the fixed link.
                link1Objects.Add(obj);
            }

            Logger.Info(
                "Selected Component = " + component.Name +
                " | Type = " + (isPin ? "PIN" : "CLAMP"));

            Logger.Info(
                "lnk1=" + link1Objects.Count +
                " lnk2=" + link2Objects.Count +
                " closed/ext=" + closedObjects.Count +
                " open/ret=" + openObjects.Count);

            /*
             * If the complete kinematic definition is unavailable,
             * apply colours, save the COJT and report that no joint was created.
             */
            if (link1Objects.Count == 0 ||
                link2Objects.Count == 0 ||
                axis1 == null ||
                axis2 == null)
            {
                Logger.Info(
                    "No complete kinematic data found. Applying colours only.");

                Logger.Info(
                    "lnk1=" + link1Objects.Count +
                    " lnk2=" + link2Objects.Count +
                    " axis1=" + (axis1 == null ? "missing" : "found") +
                    " axis2=" + (axis2 == null ? "missing" : "found"));

                Color(link1Objects, true);
                Color(link2Objects, false);

                Save(component);

                throw new Exception("__NO_JOINT__");
            }

            if (openObjects.Count == 0)
            {
                throw new Exception(
                    "Open-position geometry missing. Expected MOBILE_PARTS.2 or OPEN_POSITION.");
            }

            TxVector point1 = axis1.AbsoluteLocation.Translation;
            TxVector point2 = axis2.AbsoluteLocation.Translation;

            TxKinematicLink link1 =
                CreateLink(component, "lnk1", link1Objects);

            TxKinematicLink link2 =
                CreateLink(component, "lnk2", link2Objects);

            double targetValue = isPin
                ? CalculatePinStroke(
                    point1,
                    point2,
                    closedObjects,
                    openObjects)
                : CalculateClampAngle(
                    point1,
                    point2,
                    closedObjects,
                    openObjects);

            if (targetValue <= 0)
            {
                targetValue = isPin
                    ? 50.0
                    : 15.0 * Math.PI / 180.0;
            }

            TxJoint joint = CreateJoint(
                component,
                link1,
                link2,
                point1,
                point2,
                isPin,
                targetValue);

            string homePose =
                isPin ? "PIN_EXTEND" : "CLAMP_CLOSE";

            string endPose =
                isPin ? "PIN_RETRACT" : "CLAMP_OPEN";

            CreatePoses(
                joint,
                homePose,
                endPose,
                targetValue);

            // Apply final colours.
            Color(link1Objects, true);
            Color(link2Objects, false);

            Logger.Info("Colors applied.");

            // Delete temporary open-position reference geometry.
            DeleteObjects(openObjects);

            // Return the joint to its home position.
            joint.CurrentValue = 0;

            // Save the final COJT and end modelling.
            Save(component);

            Logger.Info("DONE: " + component.Name);
        }

        private static TxKinematicLink CreateLink(
            TxComponent component,
            string name,
            TxObjectList objects)
        {
            TxKinematicLink link =
                component.CreateLink(
                    new TxKinematicLinkCreationData(name));

            link.AddObjects(objects);

            return link;
        }

        private static TxJoint CreateJoint(
            TxComponent component,
            TxKinematicLink link1,
            TxKinematicLink link2,
            TxVector point1,
            TxVector point2,
            bool isPin,
            double maximumValue)
        {
            TxJointCreationData jointData =
                new TxJointCreationData(
                    JointName,
                    isPin
                        ? TxJoint.TxJointType.Prismatic
                        : TxJoint.TxJointType.Revolute,
                    link1,
                    link2);

            jointData.SetAxisPoints(point1, point2);

            TxJoint joint = component.CreateJoint(jointData);

            joint.HardLimits =
                new TxJointConstantHardLimits(
                    0,
                    maximumValue);

            joint.LowerSoftLimit = 0;
            joint.UpperSoftLimit = maximumValue;
            joint.CurrentValue = 0;

            joint.MaxSpeed = isPin
                ? 100
                : 90 * Math.PI / 180.0;

            joint.MaxAcceleration = joint.MaxSpeed;

            return joint;
        }

        private static void CreatePoses(
            TxJoint joint,
            string homePose,
            string endPose,
            double targetValue)
        {
            ITxDevice device = joint.Device;

            if (device == null)
                throw new Exception("joint.Device is null.");

            CreatePose(
                device,
                joint,
                homePose,
                0);

            CreatePose(
                device,
                joint,
                endPose,
                targetValue);

            TxPoseData homeData = CreatePoseData(0);

            device.CurrentPose = homeData;
            joint.CurrentValue = 0;

            Logger.Info(
                "Poses created: " +
                homePose +
                ", " +
                endPose +
                " | target=" +
                targetValue);
        }

        private static void CreatePose(
            ITxDevice device,
            TxJoint joint,
            string poseName,
            double value)
        {
            device.CreatePose(
                new TxPoseCreationData(
                    poseName,
                    CreatePoseData(value))
                {
                    CreateAtInstance = false
                });

            foreach (ITxObject obj in device.PoseList)
            {
                TxPose pose = obj as TxPose;

                if (pose == null ||
                    !EqualsIgnoreCase(pose.Name, poseName))
                {
                    continue;
                }

                TxDevicePoseData poseData =
                    new TxDevicePoseData(
                        device,
                        pose.PoseData);

                if (poseData.DoesHaveJoint(joint))
                {
                    poseData.SetJointValue(
                        joint,
                        value);

                    pose.PoseData =
                        poseData.PoseData;
                }

                return;
            }
        }

        private static TxPoseData CreatePoseData(double value)
        {
            TxPoseData poseData = new TxPoseData
            {
                JointValues = new ArrayList()
            };

            poseData.JointValues.Add(value);

            return poseData;
        }

        private static void Color(
            TxObjectList objects,
            bool isLink1)
        {
            TxColor black = new TxColor(0, 0, 0);
            TxColor yellow = new TxColor(255, 255, 0);
            TxColor orange = new TxColor(255, 165, 0);
            TxColor pink = new TxColor(255, 0, 127);
            TxColor blue = new TxColor(43, 77, 122);
            TxColor cyan = new TxColor(43, 152, 152);
            
            foreach (ITxObject obj in objects)
            {
                ITxDisplayableObject displayable =
                    obj as ITxDisplayableObject;

                if (displayable == null)
                    continue;

                string fullName =
                    (obj.Name ?? string.Empty).ToUpperInvariant();

                /*
                 * Use only the immediate parent and leaf object names.
                 *
                 * Example full name:
                 * FIXED_PIN.1\FIXED_PIN.2\RLR001_RISER\BODY1
                 *
                 * Colour key:
                 * RLR001_RISER\BODY1
                 *
                 * This prevents FIXED_PIN in an older ancestor from
                 * incorrectly making the RISER yellow.
                 */
                string colourKey = GetColourKey(fullName);

                Logger.Info(
                    "COLOUR | " +
                    (isLink1 ? "LINK1" : "LINK2") +
                    " | KEY=" + colourKey +
                    " | FULL=" + fullName);

                if (isLink1)
                {
                    // Link 1 items that must remain blue.
                    if (Any(
                            colourKey,
                            "RISER",
                            "RAISER",
                            "ID_PLATE",
                            "BLOCK",
                            "BASE",
                            "BRACKET"))
                    {
                        displayable.Color = blue;
                    }
                    else if (Has(colourKey, "U-FS_013-"))
                    {
                        displayable.Color = pink;
                    }
                    else if (Any(
                            colourKey,
                            "CAP_HEAD",
                            "SZKD",
                            "SZK",
                            "SZVD",
                            "SZV",
                            "TUENKERS",
                            "TRUNKING",
                            "EYE_BOLT",
                            "COVER",
                            "RUD-Lastbock",
                            "OVEM"))
                    {
                        displayable.Color = black;
                    }
                    else if (Any(
                            colourKey,
                            "U-FL",
                            "MYLAR",
                            "ROUGH_LOCATOR",
                            "FIXED_PIN",
                            "RETRACT_PIN",
                            "PIN.1",
                            "PIN.2"))
                    {
                        displayable.Color = yellow;
                    }
                    else if (Any(
                            colourKey,
                            "SENSOR",
                            "IGW2",
                            "IFM2",
                            "GRLA",
                            "GRAD"))
                    {
                        displayable.Color = orange;
                    }
                   



                    else
                    {
                        displayable.Color = blue;
                    }
                }
                else
                {
                    // Link 2 clamp-arm/support items stay cyan.
                    if (Any(
                            colourKey,
                            "CLAMP_ARM",
                            "ARM",
                            "HOLDER",
                            "BRACKET",
                            "BLOCK"))
                    {
                        displayable.Color = cyan;
                    }
                    else if (Has(colourKey, "U-FS_013-"))
                    {
                        displayable.Color = pink;
                    }
                    else if (Has(colourKey, "CAP_HEAD"))
                    {
                        displayable.Color = black;
                    }
                    else if (Has(colourKey, "PIN_HOLDER"))
                    {
                        displayable.Color = cyan;
                    }
                    else if (Any(
                            colourKey,
                            "U-FL",
                            "MYLAR",
                            "ROUGH_LOCATOR",
                            "RETRACT_PIN",
                            "FIXED_PIN",
                            "PIN.1",
                            "PIN.2"))
                    {
                        displayable.Color = yellow;
                    }
                    else if (Any(
                            colourKey,
                            "SENSOR",
                            "IGW2",
                            "IFM2",
                            "GRLA",
                            "GRAD"))
                    {
                        displayable.Color = orange;
                    }
                    else
                    {
                        displayable.Color = cyan;
                    }
                }
            }
        }

        private static string GetColourKey(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return string.Empty;

            string normalised =
                fullName.Replace('/', '\\');

            string[] parts =
                normalised.Split(
                    new[] { '\\' },
                    StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return normalised;

            if (parts.Length == 1)
                return parts[0];

            // Immediate parent plus leaf body.
            return parts[parts.Length - 2] +
                   "\\" +
                   parts[parts.Length - 1];
        }

        private static double CalculatePinStroke(
            TxVector axisPoint1,
            TxVector axisPoint2,
            TxObjectList extendedObjects,
            TxObjectList retractedObjects)
        {
            if (extendedObjects.Count == 0 ||
                retractedObjects.Count == 0)
            {
                return 0;
            }

            TxVector extendedCenter =
                CalculateCenter(extendedObjects);

            TxVector retractedCenter =
                CalculateCenter(retractedObjects);

            double axisX =
                axisPoint2.X - axisPoint1.X;

            double axisY =
                axisPoint2.Y - axisPoint1.Y;

            double axisZ =
                axisPoint2.Z - axisPoint1.Z;

            Normalize(
                ref axisX,
                ref axisY,
                ref axisZ);

            return Math.Abs(
                (retractedCenter.X - extendedCenter.X) * axisX +
                (retractedCenter.Y - extendedCenter.Y) * axisY +
                (retractedCenter.Z - extendedCenter.Z) * axisZ);
        }

        private static double CalculateClampAngle(
            TxVector axisPoint1,
            TxVector axisPoint2,
            TxObjectList closedObjects,
            TxObjectList openObjects)
        {
            if (closedObjects.Count == 0 ||
                openObjects.Count == 0)
            {
                return 90.0 * Math.PI / 180.0;
            }

            double degrees = Math.Abs(
                CalculateAngle(
                    axisPoint1,
                    axisPoint2,
                    CalculateCenter(closedObjects),
                    CalculateCenter(openObjects)));

            if (degrees > 180.0)
                degrees = 360.0 - degrees;

            degrees =
                Math.Round(degrees / 15.0) * 15.0;

            if (degrees <= 0)
                degrees = 15.0;

            return degrees * Math.PI / 180.0;
        }

        private static TxVector CalculateCenter(
            TxObjectList objects)
        {
            double x = 0;
            double y = 0;
            double z = 0;
            int count = 0;

            foreach (ITxObject obj in objects)
            {
                ITxLocatableObject locatable =
                    obj as ITxLocatableObject;

                if (locatable == null)
                    continue;

                TxVector point =
                    locatable.GeometricCenter.Translation;

                x += point.X;
                y += point.Y;
                z += point.Z;

                count++;
            }

            if (count == 0)
                return new TxVector(0, 0, 0);

            return new TxVector(
                x / count,
                y / count,
                z / count);
        }

        private static double CalculateAngle(
            TxVector axisPoint1,
            TxVector axisPoint2,
            TxVector closedPoint,
            TxVector openPoint)
        {
            double axisX =
                axisPoint2.X - axisPoint1.X;

            double axisY =
                axisPoint2.Y - axisPoint1.Y;

            double axisZ =
                axisPoint2.Z - axisPoint1.Z;

            Normalize(
                ref axisX,
                ref axisY,
                ref axisZ);

            double vector1X =
                closedPoint.X - axisPoint1.X;

            double vector1Y =
                closedPoint.Y - axisPoint1.Y;

            double vector1Z =
                closedPoint.Z - axisPoint1.Z;

            double vector2X =
                openPoint.X - axisPoint1.X;

            double vector2Y =
                openPoint.Y - axisPoint1.Y;

            double vector2Z =
                openPoint.Z - axisPoint1.Z;

            Project(
                axisX,
                axisY,
                axisZ,
                ref vector1X,
                ref vector1Y,
                ref vector1Z);

            Project(
                axisX,
                axisY,
                axisZ,
                ref vector2X,
                ref vector2Y,
                ref vector2Z);

            Normalize(
                ref vector1X,
                ref vector1Y,
                ref vector1Z);

            Normalize(
                ref vector2X,
                ref vector2Y,
                ref vector2Z);

            double dotProduct = Clamp(
                vector1X * vector2X +
                vector1Y * vector2Y +
                vector1Z * vector2Z,
                -1,
                1);

            double crossX =
                vector1Y * vector2Z -
                vector1Z * vector2Y;

            double crossY =
                vector1Z * vector2X -
                vector1X * vector2Z;

            double crossZ =
                vector1X * vector2Y -
                vector1Y * vector2X;

            return Math.Atan2(
                       axisX * crossX +
                       axisY * crossY +
                       axisZ * crossZ,
                       dotProduct)
                   * 180.0
                   / Math.PI;
        }

        private static void Project(
            double axisX,
            double axisY,
            double axisZ,
            ref double x,
            ref double y,
            ref double z)
        {
            double dot =
                x * axisX +
                y * axisY +
                z * axisZ;

            x -= dot * axisX;
            y -= dot * axisY;
            z -= dot * axisZ;
        }

        private static void Normalize(
            ref double x,
            ref double y,
            ref double z)
        {
            double length =
                Math.Sqrt(
                    x * x +
                    y * y +
                    z * z);

            if (length <= 0.000001)
                return;

            x /= length;
            y /= length;
            z /= length;
        }

        private static void DeleteObjects(
            TxObjectList objects)
        {
            foreach (ITxObject obj in objects)
                DeleteObject(obj);
        }

        private static void DeleteObject(object value)
        {
            ITxObject obj = value as ITxObject;

            if (obj != null &&
                obj.CanBeDeleted)
            {
                obj.Delete();
            }
        }

        private static void Save(TxComponent component)
        {
            string outputPath = Path.Combine(
                Settings.Output,
                MakeSafeFileName(component.Name) + ".cojt");

            Logger.Info("Saving: " + outputPath);

            component.EndModeling(outputPath);
        }

        private static string MakeSafeFileName(string value)
        {
            string result =
                value ?? "UnnamedComponent";

            foreach (char invalidCharacter
                     in Path.GetInvalidFileNameChars())
            {
                result =
                    result.Replace(
                        invalidCharacter,
                        '_');
            }

            return result;
        }

        private static bool EqualsIgnoreCase(
            string first,
            string second)
        {
            return string.Equals(
                first,
                second,
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool Has(
            string value,
            string searchText)
        {
            if (string.IsNullOrEmpty(value) ||
                string.IsNullOrEmpty(searchText))
            {
                return false;
            }

            return value.IndexOf(
                       searchText,
                       StringComparison.OrdinalIgnoreCase)
                   >= 0;
        }

        private static bool Any(
            string value,
            params string[] searchTexts)
        {
            foreach (string searchText in searchTexts)
            {
                if (Has(value, searchText))
                    return true;
            }

            return false;
        }

        private static bool IsOpenPosition(string name)
        {
            return Has(name, "MOBILE_PARTS.2") ||
                   Has(name, "OPEN_POSITION");       
        }

        private static bool IsClosedPosition(string name)
        {
            // Never classify open-position geometry as closed geometry.
            if (IsOpenPosition(name))
                return false;

            return Has(name, "MOBILE_PARTS.1") ||
                   Has(name, "MOBILE_PARTS");
        }

        private static bool IsPinMovingPart(string name)
        {
            return Has(name, "PIN") ||
                   Has(name, "U-FL") ||
                   Has(name, "RETRACT_PIN") ||
                   Has(name, "FIXED_PIN") ||
                   Has(name, "PIN_HOLDER") ||
                   Has(name, "PIN_EXTEND") ||
                   Has(name, "PIN_RETRACT");
        }

        private static double Clamp(
            double value,
            double minimum,
            double maximum)
        {
            if (value < minimum)
                return minimum;

            if (value > maximum)
                return maximum;

            return value;
        }
    }
}