using Narrative_Game.Models;

namespace Narrative_Game.Story
{
    internal class Story
    {
        public static List<Scene> CompleteStory()
        {
            return new List<Scene>
            {
                new Scene
                {
                    Id = "tavern_01",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "The tavern looks busy as can be.\n Rowdy patrons drinking to their heart's content, servers bringing food to the tables and a bard singing the usual ballads folks have recounted for generations.\n As you walk in and sit at the bar counter a jolly taverrn keeper looks at you."),
                        new DialogueLine ("Tavern Keeper", "Welcome to the Old Maple Inn stranger!\n How may I assist you this fine evening?", ConsoleColor.Yellow)
                    },
                    Choices = new Choice[]
                    {
                        new Choice
                        {
                            Text = "1. Order food and drink",
                            Flag = "stayed_downstairs",
                            NextId = "tavern_02"
                        },
                        new Choice
                        {
                            Text = "2. Ask for a room for the night",
                            Flag = "retired_to_room",
                            NextId = "room_night"
                        }
                    }
                },

                new Scene
                {
                    Id = "tavern_02",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "As you're enjoying your meal a few drunk patrons get into an argument.\n Soon things start getting heated and blows start flying as more and more people join in."),
                    },
                    Choices = new Choice[]
                    {
                        new Choice
                        {
                            Text = "1. Ask for a room for the night and retire",
                            Flag = "retired_to_room",
                            NextId = "room_night"
                        },
                        new Choice
                        {
                            Text = "2. Join the fight",
                            Flag = "tavern_brawl",
                            NextId = "arrested_by_guards"
                        }
                    }
                }
            };
        }
    }
}