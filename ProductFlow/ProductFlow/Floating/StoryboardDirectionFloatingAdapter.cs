using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace ProductFlow.Floating;

public abstract class StoryboardDirectionFloatingAdapter : FloatingAdapterBase, IStoryboardFloatingAdapter, IFloatingAdapter
{
	public static readonly Duration DefaultDuration = TimeSpan.FromMilliseconds(0.0);

	public static readonly KeyTime DefaultKeyTime = TimeSpan.FromMilliseconds(0.0);

	public static readonly Duration SlowMotionDuration = TimeSpan.FromMilliseconds(500.0);

	public static readonly KeyTime SlowMotionKeyTime = TimeSpan.FromMilliseconds(500.0);

	private DoubleAnimationUsingKeyFrames doubleKeyFrame;

	private DoubleKeyFrame keyFrame;

	public override double TargetValue => KeyFrame.Value;

	public virtual Storyboard Storyboard { get; }

	public DoubleKeyFrame KeyFrame => keyFrame;

	public DoubleAnimationUsingKeyFrames DoubleKeyFrame => doubleKeyFrame;

	public KeyTime FrameTime { get; set; }

	public Duration FrameDuration { get; set; }

	public StoryboardDirectionFloatingAdapter(ProductFlowDirections direction)
		: base(direction)
	{
		Storyboard = new Storyboard();
	}

	public override void Move(IFloatingMoveContext context)
	{
		if (KeyFrame == null)
		{
			throw new InvalidOperationException("当前状态无法移动，请调用Reset和Ready进行初始化故事书");
		}
		Storyboard.Dispatcher.Invoke(() =>
		{
			KeyFrame.Value += GetTranslation(context);
			if (Math.Sign(KeyFrame.Value) != 1 && DirectionFlag)
			{
				KeyFrame.Value = 0.0 - KeyFrame.Value;
			}
			Storyboard.Begin();
			if (IsTargetOutOfContainer(context))
			{
				EventHandler handler = null;
				handler = (object o, EventArgs e) =>
				{
					if (Storyboard != null)
					{
						Storyboard.Completed -= handler;
					}
					RaiseTargetOutOfContainer(new OutOfContainerContext(context, this));
				};
				Storyboard.Completed += handler;
			}
		});
	}

	public override void Ready(IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		Storyboard.SetTarget(Storyboard, control.Target);
		Storyboard.SetTargetProperty(Storyboard, new PropertyPath(ControlProperty));
		control.Container.Children.Add(control.Target);
	}

	public override void Reset(IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		controlProperty = null;
		control.Target.SetValue(ControlProperty, 0.0);
		Storyboard.Children.Clear();
		keyFrame = MakeKeyFrame();
		keyFrame.KeyTime = FrameTime;
		doubleKeyFrame = new DoubleAnimationUsingKeyFrames
		{
			KeyFrames = { KeyFrame },
			Duration = FrameDuration
		};
		Storyboard.Children.Add(DoubleKeyFrame);
		Storyboard.SetTarget(DoubleKeyFrame, control.Target);
		Storyboard.SetTargetProperty(Storyboard, new PropertyPath(ControlProperty));
	}

	protected virtual DoubleKeyFrame MakeKeyFrame()
	{
		return new SplineDoubleKeyFrame();
	}
}
