using System;

namespace ProductFlow.Floating;

public static class StoryboardDirectionFloatingAdapterExtensions
{
	public static StoryboardDirectionFloatingAdapter ResetAlwayWhenOutOfContainer(this StoryboardDirectionFloatingAdapter adapter)
	{
		return adapter.ResetWhenOutOfContainer((OutOfContainerContext x) => true);
	}

	public static T ResetOnceWhenOutOfContainer<T>(this T adapter) where T : FloatingAdapterBase
	{
		return adapter.ResetWhenOutOfContainer((OutOfContainerContext x) => false);
	}

	public static T ResetWhenOutOfContainer<T>(this T adapter, Func<OutOfContainerContext, bool> needContinue) where T : FloatingAdapterBase
	{
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		if (needContinue == null)
		{
			throw new ArgumentNullException("needContinue");
		}
		TargetOutOfContainerHandler handler = null;
		handler = (OutOfContainerContext ctx) =>
		{
			if (!needContinue(ctx))
			{
				adapter.TargetOutOfContainer -= handler;
			}
			ctx.TriggerContext.FloatingControl.Reset();
		};
		adapter.TargetOutOfContainer += handler;
		return adapter;
	}

	public static T StripWhenOutOfContainer<T>(this T adapter) where T : FloatingAdapterBase
	{
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		adapter.TargetOutOfContainer += OnAdapterTargetOutOfContainer;
		return adapter;
	}

	public static T DoWhenOutOfContainer<T>(this T adapter, TargetOutOfContainerHandler handler, bool once) where T : FloatingAdapterBase
	{
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		TargetOutOfContainerHandler handlerx = null;
		handlerx = (OutOfContainerContext ctx) =>
		{
			if (once)
			{
				adapter.TargetOutOfContainer -= handlerx;
			}
			handler(ctx);
		};
		adapter.TargetOutOfContainer += handlerx;
		return adapter;
	}

	private static void OnAdapterTargetOutOfContainer(OutOfContainerContext context)
	{
		context.Adapter.TargetOutOfContainer -= OnAdapterTargetOutOfContainer;
		context.TriggerContext.FloatingControl.Strip();
	}

	public static StoryboardDirectionFloatingAdapter InstantMove(this StoryboardDirectionFloatingAdapter adapter)
	{
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		adapter.FrameDuration = StoryboardDirectionFloatingAdapter.DefaultDuration;
		adapter.FrameTime = StoryboardDirectionFloatingAdapter.DefaultKeyTime;
		return adapter;
	}

	public static StoryboardDirectionFloatingAdapter InchingMove(this StoryboardDirectionFloatingAdapter adapter)
	{
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		adapter.FrameDuration = StoryboardDirectionFloatingAdapter.SlowMotionDuration;
		adapter.FrameTime = StoryboardDirectionFloatingAdapter.SlowMotionKeyTime;
		return adapter;
	}
}
