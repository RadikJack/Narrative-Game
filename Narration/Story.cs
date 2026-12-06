using Narrative_Game.Models;

namespace Narrative_Game.Narration
{
    internal class Story
    {
        public static List<Scene> CompleteStory( string playerName)
        {
            return new List<Scene>
            {
                new Scene
                {
                    Id = "tavern_01",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "The tavern looks busy as can be.\nRowdy patrons drinking to their heart's content, servers bringing food to the tables and a bard singing the usual ballads folks have recounted for generations.\nAs you walk in and sit at the bar counter a jolly tavern keeper looks at you."),
                        new DialogueLine ("Tavern Keeper", "Welcome to the Old Maple Inn stranger!\nHow may I assist you this fine evening?", ConsoleColor.Yellow)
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
                            NextId = "room_night"
                        }
                    }
                },

                new Scene
                {
                    Id = "tavern_02",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "As you're enjoying your meal a few drunk patrons get into an argument.\nSoon things start getting heated and blows start flying as more and more people join in.")
                    },
                    Choices = new Choice[]
                    {
                        new Choice
                        {
                            Text = "1. Ask for a room for the night and retire",
                            NextId = "room_morning"
                        },
                        new Choice
                        {
                            Text = "2. Join the fight",
                            NextId = "arrested_by_guards"
                        }
                    }
                },

                new Scene
                {
                    Id = "room_night",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "You are tired after traveling the entire day and drift into sleep as soon as you touch the pillow.\nAt some point during the night a sense of unease comes over you as your instinct, honed over long nights spent camping in the wild, kicks in and you jolt awake."),
                        new DialogueLine ("Narrator", "You quickly look around and immediatly spot a dark figure rummaging through your belongings.\nThe stranger spots you as well but you faster than him.\nYou manage to grab your sword, leaning against the side of the bed, and swing at the thief.\nAfter a short scuffle you succesfully subdue the intruder and knock him unconscious.\nThan you hear knosking at the door."),
                        new DialogueLine ("Tavern Keeper", "Sir, are you allright?\nI heard weird sounds coming from here all the way from downstairs.\nI'm coming in to check on you.", ConsoleColor.Yellow),
                        new DialogueLine ("Narrator", "The door swings open as the tavern keeper walk in and sees you tieing up the hooded figure fith a coil of rope.\nYou see surprise and annoyance wash over his face, followed by a relieved expression."),
                        new DialogueLine ("Tavern Keeper", "This damned bastards, again!\nThis hooligans have been robbing travelers in establishments all over the town in the past few weeeks, but they never came this close to the city center.\nI'm terribly sorry for this incident, I'm gonna call the guards immediately!", ConsoleColor.Yellow),
                        new DialogueLine ("Narrator", "The tavern keeper runs out of the room and scurries down the stairs.\nAbout 10 minutes later you hear steps accompanied by the clingging of armor coming from the corridor, as a group of city guards walks into your room."),
                        new DialogueLine ("City Guard 1", "Good evening sir.\nWe would like to formally thank you for your assistance. This crew has evaded capture for weeks, but finally we have one of them in custody.\nThis is a huge breakthrough in stopping their activity in our city!", ConsoleColor.Blue),
                        new DialogueLine ("City Guard 2", "We're gonna take this filth to the garrison.\nI bet a night in the dungeon is gonna loosen his tongue.", ConsoleColor.Blue),
                        new DialogueLine ("City Guard 1", "We'd like for you to follow us as well, sir.\nWe will need your statement and captain Cedric would like to have a word with you.", ConsoleColor.Blue),
                        new DialogueLine ("Narrator", "With everything that happend you doubt you could go back to sleep for the night and the prospect of talking to the captain of the City Guard got you intrigued, so you decide to follow the two guards to the garrison.")
                    },
                    Choices = new Choice[]
                    {
                        new Choice
                        {
                            Text = "1. Continue",
                            NextId = "captain's_office_01"
                        }
                    }
                },

                new Scene
                {
                    Id = "room_morning",
                    Lines = new DialogueLine[]
                    {
                        new DialogueLine ("Narrator", "You barely manage to reach your room, with your legs feeling groggy as a deep sense of sleepiness starts to overcome you.\nYou know something isn't right but you can't fight it and you fall into deep slumber as soon as you touch the bed."),
                        new DialogueLine ("Narrator", "When you wake up it's already late morning, and your head is throbbing with pain.\nYou realize you've been drugged the night before and immediatly go check your belongings.\nLuckily most of your stuff is still there but your coin purse is gone."),
                        new DialogueLine ($"{playerName}'s Thoughts", "I got drugged and robbed like a complete newby, damn it!\nBut i will get my money back and with interests.\nJudging by their methods this must be an organized crew so this probably isn't their first hit.\nThe guards must have some useful information, lets see what can I find out...", ConsoleColor.Cyan),
                        new DialogueLine ("Narrator", "You gather your stuff, rinse your face with cold water and head out of the tavern, straight towards the garrison.\nYou don't know who's behind all of this but you will find out.\nAnd whoever it is, they're gonna regret crossing your path.")
                    },
                    Choices = new Choice[]
                    {
                        new Choice
                        {
                            Text = "1. Continue",
                            NextId = "garrison"
                        }
                    }
                },


            };
        }
    }
}