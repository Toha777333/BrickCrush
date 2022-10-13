public static class IntegrationManager
{
    private static FacebookController FbController;

    public static void InitAwake()
    {
        FbController = new FacebookController();
    }

    public static void InitStart()
    {
        FbController.Initialize();
    }

}
