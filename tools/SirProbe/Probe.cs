using System;
using System.Threading;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

[ApiVersion(2, 1)]
public class SirProbe : TerrariaPlugin
{
	public override string Name => "SirProbe";
	public override Version Version => new Version(1, 0, 0, 0);
	public override string Author => "probe";
	public override string Description => "probe";

	public SirProbe(Main game) : base(game)
	{
	}

	public override void Initialize()
	{
		ServerApi.Hooks.GamePostInitialize.Register(this, OnPost);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			ServerApi.Hooks.GamePostInitialize.Deregister(this, OnPost);
		}
		base.Dispose(disposing);
	}

	private void OnPost(EventArgs args)
	{
		Thread t = new Thread(ThreadStartBody);
		t.IsBackground = true;
		t.Start();
	}

	private static void Sample(string tag)
	{
		Item dirt = new Item();
		dirt.SetDefaults(1);
		Item wood = new Item();
		wood.SetDefaults(999);
		int crafted = 0;
		for (int i = 0; i < ItemID.Sets.IsCrafted.Length; i++)
		{
			if (ItemID.Sets.IsCrafted[i] >= 0)
			{
				crafted++;
			}
		}
		TShock.Log.ConsoleInfo(string.Format(
			"[SirProbe] {0} dirtCanShimmer={1} wood999CanShimmer={2} Sets999={3} TransformToItem999={4} numRecipes={5} dirtEquiv={6} dirtRecipeIdx={7} IsCrafted1={8} craftedCount={9}",
			tag, dirt.CanShimmer(), wood.CanShimmer(), ItemID.Sets.ShimmerTransformToItem[999],
			ShimmerTransforms.GetTransformToItem(999), Recipe.numRecipes, dirt.GetShimmerEquivalentType(),
			ShimmerTransforms.GetDecraftingRecipeIndex(dirt.GetShimmerEquivalentType(true)),
			ItemID.Sets.IsCrafted[dirt.GetShimmerEquivalentType()], crafted));
	}

	private void ThreadStartBody()
	{
		try
		{
			Thread.Sleep(3000);
			Sample("T1");
			Thread.Sleep(13000);
			Sample("T2-after-reset");
			Thread.Sleep(12000);
			Sample("T3-after-load");
			TShock.Log.ConsoleInfo("[SirProbe] OK");
		}
		catch (Exception ex)
		{
			TShock.Log.ConsoleInfo("[SirProbe] EX " + ex);
		}
	}
}
