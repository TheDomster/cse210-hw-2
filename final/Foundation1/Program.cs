// Student: Dominic Emilio Clemence
// Class: CSE210 Section A3
// Assignment: Final - Foundation 1 - YouTube Videos - Abstraction

using System;

class Program
{
    static void Main(string[] args) // This is a method that serves as the entry point to create videos, attach comments, and display them
    {
        List<Video> channelVideos = new List<Video>(); // This is a behavior that creates a list to store all Video objects

        Video travelVideo = new Video(); // This is a behavior that creates and populates the first video with its details
        travelVideo._videoTitle = "Walking the Camino de Santiago: Essential Packing Guide";
        travelVideo._creator = "Mateo Morales";
        travelVideo._durationSeconds = 745;

        Comment travelComment1 = new Comment(); // This is a behavior that creates the first comment and adds it to travelVideo
        travelComment1._authorName = "Javier";
        travelComment1._message = "This packing list saved my shoulders on the first week!";
        travelVideo._commentList.Add(travelComment1);

        Comment travelComment2 = new Comment(); // This is a behavior that creates the second comment and adds it to travelVideo
        travelComment2._authorName = "Elena";
        travelComment2._message = "How many pairs of hiking socks do you recommend bringing?";
        travelVideo._commentList.Add(travelComment2);

        Comment travelComment3 = new Comment(); // This is a behavior that creates the third comment and adds it to travelVideo
        travelComment3._authorName = "Diego";
        travelComment3._message = "Great tips, especially the advice about breaking in your boots early.";
        travelVideo._commentList.Add(travelComment3);

        Video musicVideo = new Video(); // This is a behavior that creates and populates the second video with its details
        musicVideo._videoTitle = "Beginner Spanish Guitar Strumming Patterns";
        musicVideo._creator = "Carmen Navarro";
        musicVideo._durationSeconds = 1265;

        Comment musicComment1 = new Comment(); // This is a behavior that creates the first comment and adds it to musicVideo
        musicComment1._authorName = "Marta";
        musicComment1._message = "I finally got the rumba rhythm down thanks to this breakdown.";
        musicVideo._commentList.Add(musicComment1);

        Comment musicComment2 = new Comment(); // This is a behavior that creates the second comment and adds it to musicVideo
        musicComment2._authorName = "Pablo";
        musicComment2._message = "Could you do a slower close-up of the right-hand technique next?";
        musicVideo._commentList.Add(musicComment2);

        Comment musicComment3 = new Comment(); // This is a behavior that creates the third comment and adds it to musicVideo
        musicComment3._authorName = "Isabel";
        musicComment3._message = "Clear explanations and great audio quality!";
        musicVideo._commentList.Add(musicComment3);

        Video photoVideo = new Video(); // This is a behavior that creates and populates the third video with its details
        photoVideo._videoTitle = "Photographing Barcelona's Architecture at Golden Hour";
        photoVideo._creator = "Alejandro Ruiz";
        photoVideo._durationSeconds = 2150;

        Comment photoComment1 = new Comment(); // This is a behavior that creates the first comment and adds it to photoVideo
        photoComment1._authorName = "Carlos";
        photoComment1._message = "The shots of the Sagrada Familia lighting are unbelievable.";
        photoVideo._commentList.Add(photoComment1);

        Comment photoComment2 = new Comment(); // This is a behavior that creates the second comment and adds it to photoVideo
        photoComment2._authorName = "Blanca";
        photoComment2._message = "What lens did you use for the narrow street photos?";
        photoVideo._commentList.Add(photoComment2);

        Comment photoComment3 = new Comment(); // This is a behavior that creates the third comment and adds it to photoVideo
        photoComment3._authorName = "Sergio";
        photoComment3._message = "Makes me want to book a trip to Barcelona this summer.";
        photoVideo._commentList.Add(photoComment3);

        channelVideos.Add(travelVideo); // This is a behavior that adds all three Video objects into the channelVideos list
        channelVideos.Add(musicVideo);
        channelVideos.Add(photoVideo);
        foreach (Video currentVideo in channelVideos) // This is a behavior that iterates through each video and displays its summary and comments
        {
            currentVideo.ShowSummary();
            currentVideo.ShowAllComments();
            Console.WriteLine();
        }
    }
}