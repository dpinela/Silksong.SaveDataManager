namespace Silksong.SaveDataManager;

public interface IOnceSaveDataMod<T> : IOnceSaveDataMod where T : class
{
    T? OnceSaveData { get; set; }

    System.Type IOnceSaveDataMod.OnceSaveDataType => typeof(T);

    object? IOnceSaveDataMod.UntypedOnceSaveData
    {
        get => OnceSaveData;
        set => OnceSaveData = value == null ? null : (T)value;
    }
}

public interface IOnceSaveDataMod
{
    System.Type OnceSaveDataType { get; }

    object? UntypedOnceSaveData { get; set; }
}
