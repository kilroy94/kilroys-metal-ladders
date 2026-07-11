using Vintagestory.API.Common;

namespace kilroysmetalladders;

public class kilroysmetalladdersModSystem : ModSystem
{
    public override void Start(ICoreAPI api)
    {
        api.Logger.Notification("Kilroy's Metal Ladders loaded.");
    }
}
