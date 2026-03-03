namespace Session_03_Lecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Inheritance
            // create a class student
            // student => Name , Age , Major
            // create a class employee
            // employee => Name , Age , Salary
            // create a class person
            // person => Name , Age
            // student and employee is Inhertance of Person class

            // More Examples of Inheritance

            // create a class Vehicle
            // vehicle => speed 
            // create a class Car
            // car => speed , number of doors

            #endregion

            #region Association 
            // Services use other service Not part of the same class but they use each other

            // Create a class Teacher 

            // create a class projector 

            /*  
                               
                     class Teacher
                    {
                        private Projector _projector;
                    
                        public Teacher(Projector projector)
                        {
                            _projector = projector;
                        }
                    }
                                 
             */

            #endregion


            #region Aggregation
            /*
                     class Player
                    {
                        public string Name;
                    }
                    
                    class Team
                    {
                        public List<Player> Players = new();
                    }
            */
            #endregion

            #region Composition

            /*
                        class Player
                        {
                            public string Name;
                        }
                        
                        class Team
                        {
                            public List<Player> Players = new();
                        
                            public void AddPlayer(string name)
                            {
                                Players.Add(new Player { Name = name });
                            }
                        }
                */
            #endregion

            #region Dependency 

            /*
                        class Logger
                        {
                            public void Log(string message)
                            {
                                Console.WriteLine(message);
                            }
                        }
                        
                        class UserService
                        {
                            private Logger _logger;
                        
                            public UserService(Logger logger)
                            {
                                _logger = logger;
                            }
                        
                            public void CreateUser(string username)
                            {
                                // Logic to create user
                                _logger.Log($"User {username} created.");
                            }
                        }
                */
            #endregion



        }


    }
}
