public interface IListenActions
{
    public void OnStartPrimaryAction(PlayerData playerData);
    public void OnStopPrimaryAction(PlayerData playerData);
    public void OnStartSecondaryAction(PlayerData playerData);
    public void OnStopSecondaryAction(PlayerData playerData);
}
