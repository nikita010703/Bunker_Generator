using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunker_Generator {
    internal class Generator {
        Data data;
        Random rand;

        public Generator() {
            data = new Data();
            rand = new Random();
        }

        public List<string> getRandomPersonality() {
            List<string> personality = new List<string>();
            int chance;
            {
                string sex = data.sex[rand.Next() % 2];

                string race = "";
                chance = rand.Next() % 100;
                if (chance > 74)
                    race = data.race[rand.Next() % data.race.Count];

                string age = "12 лет";
                chance = rand.Next() % 100;
                if (chance < 15)
                    age = (rand.Next() % 10 + 12).ToString() + " лет";
                if (chance >= 16 && chance < 59) 
                    age = (rand.Next() % 20 + 22).ToString() + " лет";
                if (chance >= 60 && chance < 89)
                    age = (rand.Next() % 18 + 42).ToString() + " лет";
                if (chance >= 90)
                    age = (rand.Next() % 40 + 60).ToString() + " лет";

                string orientation = "";
                chance = rand.Next() % 100;
                if (chance > 49)
                    orientation = data.orientation[rand.Next() % data.orientation.Count];

                string phisique = data.phisique[rand.Next() % data.phisique.Count];
                string biology = sex + ", " + age + ". " + race + " " + orientation + " " + phisique + " телосложение";
                personality.Add(biology);
            }
            {
                string health = data.health[rand.Next() % data.health.Count];
                string status = data.healthStatus[rand.Next() % data.healthStatus.Count];
                string res = health + ". " + status;
                personality.Add(res);
            }
            {
                string phobia = data.phobia[rand.Next() % data.phobia.Count];
                personality.Add(phobia);
            }
            {
                string profession = data.profession[rand.Next() % data.profession.Count];
                string status = data.professionStatus[rand.Next() % data.professionStatus.Count];
                string res = profession + ". " + status;
                personality.Add(res);
            }
            {
                string hobby = data.hobby[rand.Next() % data.hobby.Count];
                string status = data.hobbyStatus[rand.Next() % data.hobbyStatus.Count];
                string res = hobby + " " + status;
                personality.Add(res);
            }
            {
                string feature = data.feature[rand.Next() % data.feature.Count];
                personality.Add(feature);
            }
            {
                string item = data.item[rand.Next() % data.item.Count];
                chance = rand.Next() % 100;
                if (chance > 74)
                    item += ". " + data.item[rand.Next() % data.item.Count];
                personality.Add(item);
            }
            {
                string activeSkill = data.activeSkill[rand.Next() % data.activeSkill.Count];
                personality.Add(activeSkill);
            }

            return personality;
        }

        public string getRandomCataclysm() {
            return data.cataclysm[rand.Next() % data.cataclysm.Count];
        }
    }
}
