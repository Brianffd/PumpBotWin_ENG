namespace PumpBot;

/// <summary>깜빡임이 적은 목록 컨트롤. 디자이너 도구상자에 [BufferedListView] 로 나타납니다 (프로젝트를 한 번 빌드한 뒤).</summary>
public sealed class BufferedListView : ListView
{
    public BufferedListView()
    {
        DoubleBuffered = true;
    }
}
