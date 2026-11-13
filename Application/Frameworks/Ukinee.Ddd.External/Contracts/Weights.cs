namespace Ukinee.Ddd.External.Contracts;

public interface ISyncOrderByWeight
{
    public static abstract int Value { get; }
}

public struct SyncOrderByWeight10 : ISyncOrderByWeight { public static int Value => 10; }
public struct SyncOrderByWeight20 : ISyncOrderByWeight { public static int Value => 20; }
public struct SyncOrderByWeight30 : ISyncOrderByWeight { public static int Value => 30; }
public struct SyncOrderByWeight40 : ISyncOrderByWeight { public static int Value => 40; }
public struct SyncOrderByWeight50 : ISyncOrderByWeight { public static int Value => 50; }
public struct SyncOrderByWeight60 : ISyncOrderByWeight { public static int Value => 60; }
public struct SyncOrderByWeight70 : ISyncOrderByWeight { public static int Value => 70; }
public struct SyncOrderByWeight80 : ISyncOrderByWeight { public static int Value => 80; }
public struct SyncOrderByWeight90 : ISyncOrderByWeight { public static int Value => 90; }
public struct SyncOrderByWeight999 : ISyncOrderByWeight { public static int Value => 999; }
