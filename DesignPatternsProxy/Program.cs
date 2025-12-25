using System;
using System.Reflection.Metadata.Ecma335;

public interface IVideoService
{
    string Play();
}

public class VideoService : IVideoService
{
    public string Play()
    {
        return "Playing Video";
    }
}

public class VideoServiceProxy : IVideoService
{
    private IVideoService _videoService;
    private int _views;

    public VideoServiceProxy(IVideoService videoService)
    {
        _videoService = videoService;
    }

    public string Play()
    {
        _views++;
        Console.WriteLine($"Views = {_views}");
        return _videoService.Play();
    }
        
}
class Program
{
    static void Main()
    {
        IVideoService service =
            new VideoServiceProxy(new VideoService());

        Console.WriteLine(service.Play());
        Console.WriteLine(service.Play());
        Console.WriteLine(service.Play());
    }
}
