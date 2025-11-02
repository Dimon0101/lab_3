using System.Runtime.CompilerServices;

namespace Lab_3
{
    internal class Program
    {
        public interface ICamera
        {
            string MakePhoto();
        }
        public class Photocamera : ICamera
        {
            public string MakePhoto()
            {
                return "Base photo ready";
            }
        }
        public abstract class CameraDecorator : ICamera
        {
            protected ICamera camera;

            public CameraDecorator(ICamera camera)
            {
                this.camera = camera;
            }

            public virtual string MakePhoto()
            {
                return camera.MakePhoto();
            }
        }

        public class AntiFlash : CameraDecorator
        {
            public AntiFlash(ICamera camera) : base(camera)
            { }
            public override string MakePhoto()
            {
                return "Work with ligth to make a better photo" + " | " + base.MakePhoto();
            }
        }
        public class RedEyeEffectDestroy : CameraDecorator
        {
            public RedEyeEffectDestroy(ICamera camera) : base(camera)
            { }
            public override string MakePhoto()
            {
                return "Red eye effect destroyer worked" + " | " + base.MakePhoto();
            }
        }
        public class AutoFocus : CameraDecorator
        {
            public AutoFocus(ICamera camera) : base(camera)
            { }
            public override string MakePhoto()
            {
                return "Focusing your smile" + " | " + base.MakePhoto();
            }
        }
        public class MovingObjectFix : CameraDecorator
        {
            public MovingObjectFix(ICamera camera) : base(camera)
            { }
            public override string MakePhoto()
            {
                return "Moving object focus working" + " | " + base.MakePhoto();
            }
        }
        public class PhotoConfig
        {
            public bool IsSmiling;
            public bool IsMoving;
            public bool IsRedEyeEffect;
            public bool IsFlashing;

            public PhotoConfig(bool IsSmiling, bool IsMoving, bool IsRedEyeEffect, bool isFlashing)
            {
                this.IsMoving = IsMoving;
                this.IsRedEyeEffect = IsRedEyeEffect;
                this.IsSmiling = IsSmiling;
                this.IsFlashing = isFlashing;
            }
        }
        public static string HandlingPhoto(ICamera camera, PhotoConfig conf)
        {
            ICamera builtCamera = camera;

            if (conf.IsSmiling)
            {
                builtCamera = new AutoFocus(builtCamera);
            }
            if (conf.IsMoving)
            {
                builtCamera = new MovingObjectFix(builtCamera);
            }
            if (conf.IsRedEyeEffect)
            {
                builtCamera = new RedEyeEffectDestroy(builtCamera);
            }
            if (conf.IsFlashing)
            {
                builtCamera = new AntiFlash(builtCamera);
            }
            return builtCamera.MakePhoto();
        }
        static void Main(string[] args)
        {
            Photocamera camera = new Photocamera();
            PhotoConfig conf1 = new PhotoConfig(false, true, false, true);
            PhotoConfig conf2 = new PhotoConfig(true, true, false, true);
            PhotoConfig conf3 = new PhotoConfig(true, true, true, true);
            Console.WriteLine(HandlingPhoto(camera, conf1));
            Console.WriteLine(HandlingPhoto(camera, conf2));
            Console.WriteLine(HandlingPhoto(camera, conf3));
        }
    }
}
