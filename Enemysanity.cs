using HarmonyLib;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace GunsawAP;

[HarmonyPatch(typeof(BodyScript), "Death")]
// Checks an enemy's respective location when they are killed
class EnemysanityBodyDeathPatch
{
    private static Dictionary<string, long> EnemyLocations = new()
    { // SceneName_ObjectParent/GameObjectName, LocationID
        {"tutorial1_Level2/BaseEnemy", 51623000}, // Basic Training - First Elevator Experiment
        {"tutorial1_Level2/MilkyEnemy", 51623001}, // Basic Training - Crate Drop Milky
        {"tutorial1_Level2/BaseEnemy (1)", 51623002}, // Basic Training - Death Tutorial Experiment 1
        {"tutorial1_Level2/BaseEnemy (2)", 51623003}, // Basic Training - Death Tutorial Experiment 2
        {"tutorial1_Level2/BaseEnemy (3)", 51623004}, // Basic Training - After Swimming Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (4)", 51623005}, // Basic Training - Weapon Types Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (5)", 51623006}, // Basic Training - Health Tutorial Experiment
        {"tutorial1_Level2/BaseEnemy (6)", 51623007}, // Basic Training - Focus Tutorial Experiment
        {"tutorial1_BaseEnemy", 51623009}, // Basic Training - Beneath Facility Experiment 1
        {"tutorial1_BaseEnemy (1)", 51623010}, // Basic Training - Beneath Facility Experiment 2
        {"tutorial1_BaseEnemy (2)", 51623011}, // Basic Training - Beneath Facility Experiment 3
        {"actualLevel1_Level2/BaseEnemy", 51623012}, // Lock Break - First Experiment
        {"actualLevel1_Level2/BaseEnemy (1)", 51623013}, // Lock Break - Large Elevator Experiment
        {"actualLevel1_Level2/BaseEnemy (2)", 51623014}, // Lock Break - Large Elevator Top Experiment 1
        {"actualLevel1_Level2/BaseEnemy (3)", 51623015}, // Lock Break - Large Elevator Top Experiment 2
        {"actualLevel1_Level2/BaseEnemy (4)", 51623016}, // Lock Break - Crate Drop Experiment
        {"actualLevel1_Level2/BaseEnemy (8)", 51623017}, // Lock Break - Zigzag Hallway Experiment 1
        {"actualLevel1_Level2/BaseEnemy (7)", 51623018}, // Lock Break - Zigzag Hallway Experiment 2
        {"actualLevel1_Level2/BaseEnemy (6)", 51623019}, // Lock Break - Zigzag Hallway Experiment 3
        {"actualLevel1_Level2/BaseEnemy (5)", 51623020}, // Lock Break - Zigzag Hallway Experiment 4
        {"actualLevel1_Level2/BaseEnemy (10)", 51623021}, // Lock Break - Final Hallway Experiment 1
        {"actualLevel1_Level2/BaseEnemy (11)", 51623022}, // Lock Break - Final Hallway Experiment 2
        {"actualLevel1_Level2/OrangeEnemy", 51623023}, // Lock Break - Lock C Orange
        {"campaign3_Level/BaseEnemy (1)", 51623024}, // Box Check - Entryway Experiment 1
        {"campaign3_Level/BaseEnemy", 51623025}, // Box Check - Entryway Experiment 2
        {"campaign3_OrangeEnemy", 51623026}, // Box Check - First Hallway Orange 1
        {"campaign3_Level/BaseEnemy (3)", 51623027}, // Box Check - First Hallway Experiment 1
        {"campaign3_Level/BaseEnemy (4)", 51623028}, // Box Check - First Hallway Experiment 2
        {"campaign3_Level/OrangeEnemy", 51623029}, // Box Check - First Hallway Orange 2
        {"campaign3_Level/OrangeEnemy (1)", 51623030}, // Box Check - First Hallway Orange 3
        {"campaign3_Level/BaseEnemy (6)", 51623031}, // Box Check - Second Hallway Experiment
        {"campaign3_Level/BaseEnemy (7)", 51623032}, // Box Check - Third Hallway Experiment 1
        {"campaign3_Level/BaseEnemy (8)", 51623033}, // Box Check - Third Hallway Experiment 2
        {"campaign3_OrangeEnemy (2)", 51623034}, // Box Check - Fourth Hallway Orange
        {"campaign3_Level/BaseEnemy (10)", 51623035}, // Box Check - Door A Experiment
        {"campaign3_Level/BaseEnemy (11)", 51623036}, // Box Check - Door A Elevator Experiment
        {"campaign4_BaseEnemy", 51623037}, // Green Skies - First Outpost Lower Left Experiment 1
        {"campaign4_OrangeEnemy", 51623038}, // Green Skies - First Outpost Lower Left Orange
        {"campaign4_BaseEnemy (1)", 51623039}, // Green Skies - First Outpost Lower Left Experiment 2
        {"campaign4_BaseEnemy (3)", 51623040}, // Green Skies - First Outpost Upper Left Experiment
        {"campaign4_BaseEnemy (2)", 51623041}, // Green Skies - First Outpost Lower Middle Experiment
        {"campaign4_OrangeEnemy (2)", 51623042}, // Green Skies - First Outpost Upper Middle Orange
        {"campaign4_OrangeEnemy (1)", 51623043}, // Green Skies - First Outpost Lower Right Orange
        {"campaign4_BaseEnemy (4)", 51623044}, // Green Skies - First Outpost Rooftop Leftside Experiment
        {"campaign4_BaseEnemy (5)", 51623045}, // Green Skies - First Outpost Rooftop Rightside Experiment
        {"campaign4_OrangeEnemy (3)", 51623046}, // Green Skies - Second Outpost Lower Left Orange
        {"campaign4_BaseEnemy (6)", 51623047}, // Green Skies - Second Outpost Upper Right Experiment
        {"campaign4_BaseEnemy (7)", 51623048}, // Green Skies - Second Outpost Outside Experiment 1
        {"campaign4_OrangeEnemy (4)", 51623049}, // Green Skies - Second Outpost Outside Orange
        {"campaign4_BaseEnemy (8)", 51623050}, // Green Skies - Second Outpost Outside Experiment 2
        {"campaign4_BaseEnemy (9)", 51623051}, // Green Skies - Lake Experiment 1
        {"campaign4_OrangeEnemy (5)", 51623052}, // Green Skies - Lake Orange
        {"campaign4_BaseEnemy (10)", 51623053}, // Green Skies - Lake Experiment 2
        {"campaign4_OrangeEnemy (6)", 51623054}, // Green Skies - Third Outpost Lower Left Orange
        {"campaign4_BaseEnemy (11)", 51623055}, // Green Skies - Third Outpost Upper Left Experiment
        {"campaign4_BaseEnemy (12)", 51623056}, // Green Skies - Third Outpost Upper Right Experiment
        {"campaign4_BaseEnemy (13)", 51623057}, // Green Skies - Third Outpost Lower Right Experiment
        {"campaign5_MilkyEnemy", 51623058}, // Zigzag - Guard Milky
        {"campaign5_BaseEnemy", 51623059}, // Zigzag - Entryway Experiment
        {"campaign5_OrangeEnemy", 51623060}, // Zigzag - Entryway Orange
        {"campaign5_BaseEnemy (1)", 51623061}, // Zigzag - Entryway Elevator Experiment
        {"campaign5_BaseEnemy (2)", 51623062}, // Zigzag - Second Floor Experiment 1
        {"campaign5_MilkyEnemy (1)", 51623063}, // Zigzag - Second Floor Milky
        {"campaign5_OrangeEnemy (1)", 51623064}, // Zigzag - Second Floor Orange
        {"campaign5_BaseEnemy (3)", 51623065}, // Zigzag - Second Floor Experiment 2
        {"campaign5_BaseEnemy (4)", 51623066}, // Zigzag - Leftside Experiment
        {"campaign5_OrangeEnemy (2)", 51623067}, // Zigzag - Leftside Orange
        {"campaign5_BaseEnemy (6)", 51623068}, // Zigzag - Leftside Rooftop Experiment 1
        {"campaign5_BaseEnemy (7)", 51623069}, // Zigzag - Leftside Rooftop Experiment 2
        {"campaign5_BaseEnemy (8)", 51623070}, // Zigzag - Leftside Rooftop Experiment 3
        {"campaign5_BaseEnemy (5)", 51623071}, // Zigzag - Cargo Room Experiment
        {"campaign5_BaseEnemy (10)", 51623072}, // Zigzag - Big Room Fourth Floor Experiment
        {"campaign5_BaseEnemy (9)", 51623073}, // Zigzag - Big Room Rooftop Experiment
        {"campaign5_MilkyEnemy (2)", 51623074}, // Zigzag - Big Room Rooftop Milky
        {"campaign5_OrangeEnemy (3)", 51623075}, // Zigzag - Big Room Fourth Floor Orange
        {"campaign5_BaseEnemy (11)", 51623076}, // Zigzag - Big Room Third Floor Experiment
        {"campaign5_OrangeEnemy (4)", 51623077}, // Zigzag - Big Room Third Floor Orange
        {"campaign5_BaseEnemy (12)", 51623078}, // Zigzag - Big Room Second Floor Experiment
        {"campaign5_BaseEnemy (13)", 51623079}, // Zigzag - Big Room First Floor Experiment 1
        {"campaign5_MilkyEnemy (3)", 51623080}, // Zigzag - Big Room First Floor Milky
        {"campaign5_OrangeEnemy (5)", 51623081}, // Zigzag - Big Room Second Floor Orange
        {"campaign5_BaseEnemy (14)", 51623082}, // Zigzag - Big Room First Floor Experiment 2
        {"campaign6_OrangeEnemy", 51623083}, // Downdrops - Lock A Hallway Orange
        {"campaign6_MilkyEnemy", 51623084}, // Downdrops - Lock A Hallway Milky
        {"campaign6_BaseEnemy", 51623085}, // Downdrops - Lock A Hallway Experiment
        {"campaign6_BaseEnemy (1)", 51623086}, // Downdrops - Lock A Lower Experiment 1
        {"campaign6_BaseEnemy (2)", 51623087}, // Downdrops - Lock A Lower Experiment 2
        {"campaign6_OrangeEnemy (1)", 51623088}, // Downdrops - Lock A Upper Orange
        {"campaign6_BaseEnemy (3)", 51623089}, // Downdrops - Lock A Upper Experiment 1
        {"campaign6_BaseEnemy (4)", 51623090}, // Downdrops - Lock A Upper Experiment 2
        {"campaign6_OrangeEnemy (2)", 51623091}, // Downdrops - Lock A Lower Orange
        {"campaign6_OrangeEnemy (3)", 51623092}, // Downdrops - GARBAGE Orange
        {"campaign6_BaseEnemy (6)", 51623093}, // Downdrops - CREATURES Experiment 1
        {"campaign6_BaseEnemy (7)", 51623094}, // Downdrops - CREATURES Experiment 2
        {"campaign6_MilkyEnemy (1)", 51623095}, // Downdrops - Final Hallway Milky 1
        {"campaign6_BaseEnemy (8)", 51623096}, // Downdrops - Final Hallway Experiment 1
        {"campaign6_OrangeEnemy (4)", 51623097}, // Downdrops - Final Hallway Orange 1
        {"campaign6_BaseEnemy (9)", 51623098}, // Downdrops - Final Hallway Experiment 2
        {"campaign6_OrangeEnemy (5)", 51623099}, // Downdrops - Final Hallway Orange 2
        {"campaign6_MilkyEnemy (2)", 51623100}, // Downdrops - Final Hallway Milky 2
        {"campaign6_BaseEnemy (10)", 51623101}, // Downdrops - Rising Elevator Experiment
        {"campaign6_OrangeEnemy (6)", 51623102}, // Downdrops - Rising Elevator Orange 1
        {"campaign6_MilkyEnemy (3)", 51623103}, // Downdrops - Rising Elevator Milky
        {"campaign6_OrangeEnemy (7)", 51623104}, // Downdrops - Rising Elevator Orange 2
        {"campaign7_BaseEnemy (1)", 51623105}, // Crush Forces - Outside Experiment
        {"campaign7_BaseEnemy", 51623106}, // Crush Forces - Entrance Hallway Experiment
        {"campaign7_OrangeEnemy", 51623107}, // Crush Forces - Crushers Upper Left Orange
        {"campaign7_BaseEnemy (2)", 51623108}, // Crush Forces - Crushers Lower Right Experiment
        {"campaign7_LeapyEnemy (1)", 51623109}, // Crush Forces - Curshers Lower Left Leapy
        {"campaign7_LeapyEnemy", 51623110}, // Crush Forces - Door A Leapy
        {"campaign7_MilkyEnemy", 51623111}, // Crush Forces - Door A Milky
        {"campaign7_OrangeEnemy (1)", 51623112}, // Crush Forces - Door B Orange
        {"campaign7_OrangeEnemy (2)", 51623113}, // Crush Forces - Door A Orange
        {"campaign7_BaseEnemy (4)", 51623114}, // Crush Forces - Door A Experiment
        {"campaign7_LeapyEnemy (2)", 51623115}, // Crush Forces - Elevator Top Leapy
        {"campaign7_MilkyEnemy (1)", 51623116}, // Crush Forces - Zigzag Fifth Floor Milky
        {"campaign7_OrangeEnemy (3)", 51623117}, // Crush Forces - Zigzag Fifth Floor Orange
        {"campaign7_BaseEnemy (5)", 51623118}, // Crush Forces - Zigzag Fifth Floor Experiment
        {"campaign7_OrangeEnemy (4)", 51623119}, // Crush Forces - Zigzag Fourth Floor Orange
        {"campaign7_BaseEnemy (7)", 51623120}, // Crush Forces - Zigzag Fourth Floor Experiment
        {"campaign7_MilkyEnemy (2)", 51623121}, // Crush Forces - Zigzag Third Floor Milky
        {"campaign7_LeapyEnemy (3)", 51623122}, // Crush Forces - Zigzag Third Floor Leapy
        {"campaign7_BaseEnemy (6)", 51623123}, // Crush Forces - Zigzag Second Floor Experiment
        {"campaign7_MilkyEnemy (3)", 51623124}, // Crush Forces - Zigzag First Floor Milky
        {"campaign7_LeapyEnemy (4)", 51623125}, // Crush Forces - Zigzag First Floor Leapy
        {"campaign7_BaseEnemy (8)", 51623126}, // Crush Forces - Zigzag First Floor Experiment
        {"campaign7_OrangeEnemy (6)", 51623127}, // Crush Forces - Zigzag First Floor Orange
        {"campaign8_Level/MilkyEnemy", 51623128}, // Mount Basins - First Outpost Milky
        {"campaign8_Level/LeapyEnemy", 51623129}, // Mount Basins - Second Outpost Topside Leapy
        {"campaign8_Level/BaseEnemy", 51623130}, // Mount Basins - Second Outpost Experiment 1
        {"campaign8_Level/BaseEnemy (1)", 51623131}, // Mount Basins - Second Outpost Experiment 2
        {"campaign8_Level/OrangeEnemy", 51623132}, // Mount Basins - Second Outpost Orange
        {"campaign8_Level/LeapyEnemy (1)", 51623133}, // Mount Basins - Second Outpost Leapy
        {"campaign8_Level/MilkyEnemy (1)", 51623134}, // Mount Basins - Second Outpost Milky
        {"campaign8_Level/MilkyEnemy (2)", 51623135}, // Mount Basins - Before Third Outpost Milky
        {"campaign8_Level/LeapyEnemy (2)", 51623136}, // Mount Basins - Before Third Outpost Leapy 1
        {"campaign8_Level/OrangeEnemy (1)", 51623137}, // Mount Basins - Before Third Outpost Orange
        {"campaign8_Level/BaseEnemy (2)", 51623138}, // Mount Basins - Before Third Outpost Experiment
        {"campaign8_Level/LeapyEnemy (3)", 51623139}, // Mount Basins - Before Third Outpost Leapy 2
        {"campaign8_Level/LeapyEnemy (5)", 51623140}, // Mount Basins - Third Outpost First Floor Leapy
        {"campaign8_Level/OrangeEnemy (2)", 51623141}, // Mount Basins - Third Outpost First Floor Orange
        {"campaign8_Level/MilkyEnemy (3)", 51623142}, // Mount Basins - Third Outpost Second Floor Milky 1
        {"campaign8_Level/BaseEnemy (3)", 51623143}, // Mount Basins - Third Outpost First Floor Experiment 1
        {"campaign8_LeapyEnemy (6)", 51623144}, // Mount Basins - Third Outpost Third Floor Leapy
        {"campaign8_BaseEnemy (4)", 51623145}, // Mount Basins - Third Outpost Second Floor Experiment
        {"campaign8_OrangeEnemy (3)", 51623146}, // Mount Basins - Third Outpost Second Floor Orange
        {"campaign8_MilkyEnemy (4)", 51623147}, // Mount Basins - Third Outpost Second Floor Milky 2
        {"campaign8_Level/BaseEnemy (5)", 51623148}, // Mount Basins - Third Outpost First Floor Experiment 2
        {"campaign8_Level/OrangeEnemy (4)", 51623149}, // Mount Basins - Pillars Orange
        {"campaign8_Level/LeapyEnemy (4)", 51623150}, // Mount Basins - Pillars Cave Leapy
        {"campaign8_Level/AlbinoEnemy", 51623151}, // Mount Basins - Pillars Cave Albino
        {"campaign8_Level/BaseEnemy (6)", 51623152}, // Mount Basins - Pillars Experiment
        {"campaign8_Level/MilkyEnemy (5)", 51623153}, // Mount Basins - Pillars Milky
        {"campaign8_Level/BaseEnemy (7)", 51623154}, // Mount Basins - Before Exit Experiment
        {"campaign8_Level/MilkyEnemy (6)", 51623155}, // Mount Basins - Before Exit Milky
        {"campaign9_BaseEnemy", 51623156}, // Blue Sewers - Entry Hallway Experiment 1
        {"campaign9_OrangeEnemy", 51623157}, // Blue Sewers - Entry Hallway Orange
        {"campaign9_BaseEnemy (1)", 51623158}, // Blue Sewers - Entry Hallway Experiment 2
        {"campaign9_LeapyEnemy", 51623159}, // Blue Sewers - Entry Hallway Leapy
        {"campaign9_ChompyEnemy", 51623160}, // Blue Sewers - Funnel Room Chompy
        {"campaign9_MilkyEnemy", 51623161}, // Blue Sewers - Funnel Room Milky
        {"campaign9_BaseEnemy (2)", 51623162}, // Blue Sewers - Funnel Room Experiment
        {"campaign9_LeapyEnemy (1)", 51623163}, // Blue Sewers - Funnel Room Leapy
        {"campaign9_ChompyEnemy (1)", 51623164}, // Blue Sewers - Pool Chompy 1
        {"campaign9_BaseEnemy (3)", 51623165}, // Blue Sewers - Pool Dead End Experiment 1
        {"campaign9_BaseEnemy (4)", 51623166}, // Blue Sewers - Pool Dead End Experiment 2
        {"campaign9_MilkyEnemy (1)", 51623167}, // Blue Sewers - Pool Milky
        {"campaign9_LeapyEnemy (2)", 51623168}, // Blue Sewers - Pool Leapy
        {"campaign9_ChompyEnemy (2)", 51623169}, // Blue Sewers - Pool Chompy 2
        {"campaign9_ChompyEnemy (3)", 51623170}, // Blue Sewers - Elevator Chompy
        {"campaign9_LeapyEnemy (3)", 51623171}, // Blue Sewers - Elevator Leapy
        {"campaign9_BaseEnemy (5)", 51623172}, // Blue Sewers - Heart Hallway Experiment
        {"campaign9_OrangeEnemy (1)", 51623173}, // Blue Sewers - Heart Hallway Orange
        {"campaign9_MilkyEnemy (2)", 51623174}, // Blue Sewers - Heart Hallway Milky
        {"campaign9_LeapyEnemy (4)", 51623175}, // Blue Sewers - Heart Hallway Leapy
        {"campaign9_ChompyEnemy (4)", 51623176}, // Blue Sewers - Gate One Chompy
        {"campaign9_OrangeEnemy (2)", 51623177}, // Blue Sewers - Gate Two Orange
        {"campaign9_BaseEnemy (6)", 51623178}, // Blue Sewers - Sliding Hallway Experiment
        {"campaign9_BaseEnemy (7)", 51623179}, // Blue Sewers - Exit Hallway Experiment
        {"campaign9_OrangeEnemy (3)", 51623180}, // Blue Sewers - Exit Hallway Orange
        {"campaign9_LeapyEnemy (5)", 51623181}, // Blue Sewers - Exit Hallway Leapy
        {"campaign10_MilkyEnemy", 51623182}, // Weird Technology - First Building Milky
        {"campaign10_LeapyEnemy", 51623183}, // Weird Technology - First Building Leapy
        {"campaign10_ChompyEnemy", 51623184}, // Weird Technology - First Building Chompy
        {"campaign10_BaseEnemy", 51623185}, // Weird Technology - First Building Underside Experiment
        {"campaign10_OrangeEnemy (1)", 51623186}, // Weird Technology - Cliffside Orange
        {"campaign10_LeapyEnemy (2)", 51623187}, // Weird Technology - Cliffside Leapy
        {"campaign10_ChompyEnemy (2)", 51623188}, // Weird Technology - Lake Chompy
        {"campaign10_OrangeEnemy (2)", 51623189}, // Weird Technology - E.O. Orange
        {"campaign10_ChompyEnemy (4)", 51623190}, // Weird Technology - E.O. Chompy
        {"campaign10_MilkyEnemy (3)", 51623191}, // Weird Technology - E.O. Milky 1
        {"campaign10_MilkyEnemy (4)", 51623192}, // Weird Technology - E.O. Milky 2
        {"campaign10_BaseEnemy (1)", 51623193}, // Weird Technology - Unarmed Experiment
        {"campaign10_ChompyEnemy (5)", 51623194}, // Weird Technology - Sawmill Chompy 1
        {"campaign10_LeapyEnemy (3)", 51623195}, // Weird Technology - Sawmill Leapy 1
        {"campaign10_BaseEnemy (2)", 51623196}, // Weird Technology - Sawmill Experiment
        {"campaign10_MilkyEnemy (5)", 51623197}, // Weird Technology - Sawmill Milky 1
        {"campaign10_OrangeEnemy (3)", 51623198}, // Weird Technology - Sawmill Orange 1
        {"campaign10_ChompyEnemy (6)", 51623199}, // Weird Technology - Sawmill Chompy 2
        {"campaign10_LeapyEnemy (4)", 51623200}, // Weird Technology - Sawmill Leapy 2
        {"campaign10_OrangeEnemy (4)", 51623201}, // Weird Technology - Sawmill Orange 2
        {"campaign10_MilkyEnemy (6)", 51623202}, // Weird Technology - Sawmill Milky 2
        {"campaign10_BaseEnemy (6)", 51623203}, // Weird Technology - Underground Corridor Experiment 1
        {"campaign10_BaseEnemy (5)", 51623204}, // Weird Technology - Underground Corridor Experiment 2
        {"campaign10_MilkyEnemy (9)", 51623205}, // Weird Technology - Underground Corridor Milky
        {"campaign10_OrangeEnemy", 51623206}, // Weird Technology - Underground Corridor Orange 1
        {"campaign10_LeapyEnemy (6)", 51623207}, // Weird Technology - Underground Corridor Leapy 1
        {"campaign10_ChompyEnemy (8)", 51623208}, // Weird Technology - Underground Corridor Chompy
        {"campaign10_OrangeEnemy (6)", 51623209}, // Weird Technology - Underground Corridor Orange 2
        {"campaign10_BaseEnemy (7)", 51623210}, // Weird Technology - Underground Corridor Experiment 3
        {"campaign10_LeapyEnemy (7)", 51623211}, // Weird Technology - Underground Corridor Leapy 2
        {"campaign10_BaseEnemy (8)", 51623212}, // Weird Technology - Underground Corridor Experiment 4
        {"campaign10_BaseEnemy (3)", 51623213}, // Weird Technology - Weightless Experiment
        {"campaign10_BaseEnemy (4)", 51623214}, // Weird Technology - Low Gravity Experiment 1
        {"campaign10_OrangeEnemy (5)", 51623215}, // Weird Technology - Low Gravity Orange
        {"campaign10_ChompyEnemy (9)", 51623216}, // Weird Technology - Low Gravity Chompy
        {"campaign10_LeapyEnemy (5)", 51623217}, // Weird Technology - Low Gravity Leapy
        {"campaign10_BaseEnemy (9)", 51623218}, // Weird Technology - Low Gravity Experiment 2
        {"campaign10_MilkyEnemy (8)", 51623219}, // Weird Technology - Low Gravity Milky
        {"campaign11_BaseEnemy (2)", 51623220}, // Foggy Whites - Before Ice Ramp Experiment
        {"campaign11_RozaEnemy", 51623221}, // Foggy Whites - Ice Valley Roza 1
        {"campaign11_OrangeEnemy", 51623222}, // Foggy Whites - Ice Valley Orange 1
        {"campaign11_LeapyEnemy", 51623223}, // Foggy Whites - Ice Valley Leapy
        {"campaign11_RozaEnemy (2)", 51623224}, // Foggy Whites - Ice Valley Roza 2
        {"campaign11_ChompyEnemy", 51623225}, // Foggy Whites - Ice Valley Chompy
        {"campaign11_OrangeEnemy (1)", 51623226}, // Foggy Whites - Ice Valley Orange 2
        {"campaign11_RozaEnemy (1)", 51623227}, // Foggy Whites - Facility Left Outside Roza
        {"campaign11_LeapyEnemy (1)", 51623228}, // Foggy Whites - Facility Left Outside Leapy
        {"campaign11_ChompyEnemy (1)", 51623229}, // Foggy Whites - Facility Left Outside Chompy
        {"campaign11_BaseEnemy", 51623230}, // Foggy Whites - Facility Left Outside Experiment
        {"campaign11_MilkyEnemy", 51623231}, // Foggy Whites - Facility Left Rooftop Milky
        {"campaign11_OrangeEnemy (2)", 51623232}, // Foggy Whites - Facility Left Floor 8 Orange
        {"campaign11_RozaEnemy (3)", 51623233}, // Foggy Whites - Facility Left Floor 7 Roza
        {"campaign11_LeapyEnemy (2)", 51623234}, // Foggy Whites - Facility Left Floor 5 Leapy
        {"campaign11_MilkyEnemy (1)", 51623235}, // Foggy Whites - Facility Left Floor 4 Milky
        {"campaign11_ChompyEnemy (2)", 51623236}, // Foggy Whites - Facility Left Floor 3 Chompy
        {"campaign11_BaseEnemy (1)", 51623237}, // Foggy Whites - Facility Left Floor 2 Experiment
        {"campaign11_BaseEnemy (3)", 51623238}, // Foggy Whites - Facility Valley Experiment
        {"campaign11_OrangeEnemy (3)", 51623239}, // Foggy Whites - Facility Right Floor 2 Orange
        {"campaign11_LeapyEnemy (3)", 51623240}, // Foggy Whites - Facility Right Floor 3 Leapy
        {"campaign11_ChompyEnemy (3)", 51623241}, // Foggy Whites - Facility Right Floor 4 Chompy
        {"campaign11_MilkyEnemy (2)", 51623242}, // Foggy Whites - Facility Right Floor 5 Milky
        {"campaign11_RozaEnemy (4)", 51623243}, // Foggy Whites - Facility Right Floor 5 Roza
        {"campaign11_LeapyEnemy (4)", 51623244}, // Foggy Whites - Facility Right Floor 6 Leapy
        {"campaign11_BaseEnemy (4)", 51623245}, // Foggy Whites - Facility Right Floor 6 Experiment
        {"campaign11_RozaEnemy (5)", 51623246}, // Foggy Whites - Facility Right Roof Roza
        {"campaign11_MilkyEnemy (3)", 51623247}, // Foggy Whites - Facility Right Roof Milky
        {"campaign11_OrangeEnemy (4)", 51623248}, // Foggy Whites - Facility Right Roof Orange
        {"campaign12_OrangeEnemy", 51623249}, // Rooftops - Starting Pillars Orange
        {"campaign12_LeapyEnemy", 51623250}, // Rooftops - Starting Pillars Leapy
        {"campaign12_RozaEnemy", 51623251}, // Rooftops - Starting Pillars Roza
        {"campaign12_BaseEnemy", 51623252}, // Rooftops - Starting Pillars Experiment
        {"campaign12_ChompyEnemy", 51623253}, // Rooftops - Lower Tower Chompy
        {"campaign12_RozaEnemy (1)", 51623254}, // Rooftops - Lower Tower Roza
        {"campaign12_OrangeEnemy (1)", 51623255}, // Rooftops - Lower Tower Orange
        {"campaign12_MilkyEnemy (2)", 51623256}, // Rooftops - Lower Tower Milky
        {"campaign12_BaseEnemy (1)", 51623257}, // Rooftops - Lower Tower Experiment
        {"campaign12_LeapyEnemy (1)", 51623258}, // Rooftops - Lower Tower Leapy
        {"campaign12_OrangeEnemy (2)", 51623259}, // Rooftops - Tower Balcony Orange
        {"campaign12_MilkyEnemy (1)", 51623260}, // Rooftops - Tower Balcony Milky
        {"campaign12_OrangeEnemy (3)", 51623261}, // Rooftops - Middle Tower Orange
        {"campaign12_LeapyEnemy (2)", 51623262}, // Rooftops - Middle Tower Leapy
        {"campaign12_MilkyEnemy (3)", 51623263}, // Rooftops - Middle Tower Milky
        {"campaign12_RozaEnemy (2)", 51623264}, // Rooftops - Middle Tower Roza
        {"campaign12_ChompyEnemy (1)", 51623265}, // Rooftops - Upper Tower Chompy
        {"campaign12_BaseEnemy (2)", 51623266}, // Rooftops - Upper Tower Experiment
        {"campaign12_MilkyEnemy", 51623267}, // Rooftops - Upper Tower Milky
        {"campaign12_LeapyEnemy (3)", 51623268}, // Rooftops - Tower Rooftop Leapy
        {"campaign12_LeapyEnemy (4)", 51623269}, // Rooftops - Ramp Elevator Level 3 Leapy
        {"campaign12_MilkyEnemy (4)", 51623270}, // Rooftops - Ramp Elevator Level 3 Milky
        {"campaign12_RozaEnemy (3)", 51623271}, // Rooftops - Ramp Elevator Level 2 Roza
        {"campaign12_ChompyEnemy (2)", 51623272}, // Rooftops - Ramp Elevator Level 2 Chompy
        {"campaign12_OrangeEnemy (4)", 51623273}, // Rooftops - Ramp Elevator Level 1 Orange
        {"campaign12_BaseEnemy (3)", 51623274}, // Rooftops - Ramp Elevator Level 1 Experiment
        {"campaign12_BaseEnemy (4)", 51623275}, // Rooftops - Descending Rooftops Experiment 1
        {"campaign12_RozaEnemy (4)", 51623276}, // Rooftops - Descending Rooftops Roza 1
        {"campaign12_ChompyEnemy (3)", 51623277}, // Rooftops - Descending Rooftops Chompy
        {"campaign12_BaseEnemy (5)", 51623278}, // Rooftops - Descending Rooftops Experiment 2
        {"campaign12_RozaEnemy (5)", 51623279}, // Rooftops - Descending Rooftops Roza 2
        {"campaign12_LeapyEnemy (5)", 51623280}, // Rooftops - Descending Rooftops Leapy
        {"campaign12_OrangeEnemy (5)", 51623281}, // Rooftops - Descending Rooftops Orange
        {"campaign13_BaseEnemy", 51623282}, // Vanished Forts - First Fort Entrance Experiment
        {"campaign13_CarverEnemy", 51623283}, // Vanished Forts - First Fort Entrance Voyager
        {"campaign13_RozaEnemy", 51623284}, // Vanished Forts - Ice Hallway Roza
        {"campaign13_BaseEnemy (1)", 51623285}, // Vanished Forts - Ice Hallway Experiment 1
        {"campaign13_LeapyEnemy", 51623286}, // Vanished Forts - Ice Hallway Leapy
        {"campaign13_CarverEnemy (1)", 51623287}, // Vanished Forts - Ice Hallway Voyager
        {"campaign13_ChompyEnemy", 51623288}, // Vanished Forts - Ice Hallway Chompy
        {"campaign13_OrangeEnemy", 51623289}, // Vanished Forts - Ice Hallway Orange
        {"campaign13_BaseEnemy (2)", 51623290}, // Vanished Forts - Ice Hallway Experiment 2
        {"campaign13_MilkyEnemy", 51623291}, // Vanished Forts - Ice Hallway Milky
        {"campaign13_LeapyEnemy (1)", 51623292}, // Vanished Forts - First Fort Exit Leapy
        {"campaign13_BaseEnemy (3)", 51623293}, // Vanished Forts - First Fort Exit Experiment
        {"campaign13_RozaEnemy (1)", 51623294}, // Vanished Forts - First Fort Exit Roza
        {"campaign13_ChompyEnemy (1)", 51623295}, // Vanished Forts - First Fort Exit Rooftop Chompy
        {"campaign13_OrangeEnemy (1)", 51623296}, // Vanished Forts - Second Fort Elevator Bottom Orange
        {"campaign13_CarverEnemy (2)", 51623297}, // Vanished Forts - Second Fort Elevator Bottom Voyager
        {"campaign13_CarverEnemy (3)", 51623298}, // Vanished Forts - Second Fort Top Voyager
        {"campaign13_RozaEnemy (2)", 51623299}, // Vanished Forts - Second Fort Top Roza
        {"campaign13_ChompyEnemy (2)", 51623300}, // Vanished Forts - Second Fort Top Chompy
        {"campaign13_MilkyEnemy (1)", 51623301}, // Vanished Forts - Second Fort Top Milky
        {"campaign13_BaseEnemy (4)", 51623302}, // Vanished Forts - Second Fort Fifth Floor Experiment
        {"campaign13_LeapyEnemy (2)", 51623303}, // Vanished Forts - Second Fort Fifth Floor Leapy
        {"campaign13_CarverEnemy (4)", 51623304}, // Vanished Forts - Second Fort Fourth Floor Voyager
        {"campaign13_ChompyEnemy (3)", 51623305}, // Vanished Forts - Second Fort Third Floor Chompy
        {"campaign13_RozaEnemy (3)", 51623306}, // Vanished Forts - Second Fort Second Floor Roza
        {"campaign13_OrangeEnemy (2)", 51623307}, // Vanished Forts - Ice Pool Orange
        {"campaign13_CarverEnemy (5)", 51623308}, // Vanished Forts - Ice Pool Voyager
        {"campaign13_MilkyEnemy (2)", 51623309}, // Vanished Forts - Third Fort Fourth Floor Milky
        {"campaign13_ChompyEnemy (4)", 51623310}, // Vanished Forts - Third Fort Fourth Floor Chompy
        {"campaign13_RozaEnemy (4)", 51623311}, // Vanished Forts - Third Fort Fourth Floor Roza
        {"campaign13_BaseEnemy (5)", 51623312}, // Vanished Forts - Third Fort Third Floor Experiment
        {"campaign13_LeapyEnemy (3)", 51623313}, // Vanished Forts - Third Fort Third Floor Leapy
        {"campaign13_ChompyEnemy (5)", 51623314}, // Vanished Forts - Third Fort Second Floor Chompy
        {"campaign13_MilkyEnemy (3)", 51623315}, // Vanished Forts - Third Fort Second Floor Milky
        {"campaign13_CarverEnemy (6)", 51623316}, // Vanished Forts - Third Fort First Floor Voyager
        {"campaign13_MilkyEnemy (4)", 51623317}, // Vanished Forts - Third Fort First Floor Milky
        {"campaign13_RozaEnemy (5)", 51623318}, // Vanished Forts - Third Fort First Floor Roza
        {"campaign13_ChompyEnemy (6)", 51623319}, // Vanished Forts - Third Fort Underside Chompy
        {"campaign13_BaseEnemy (6)", 51623320}, // Vanished Forts - Third Fort Underside Experiment
        {"campaign14_CarverEnemy", 51623321}, // Acid Plant - Employee Public Acid Bath Voyager
        {"campaign14_BaseEnemy", 51623322}, // Acid Plant - Employee Public Acid Bath Experiment
        {"campaign14_OrangeEnemy", 51623323}, // Acid Plant - Unarmed Orange
        {"campaign14_BaseEnemy (1)", 51623324}, // Acid Plant - Employee Saw Bath Experiment
        {"campaign14_LeapyEnemy", 51623325}, // Acid Plant - Employee Saw Bath Leapy
        {"campaign14_MilkyEnemy", 51623326}, // Acid Plant - Employee Saw Bath Milky
        {"campaign14_CarverEnemy (2)", 51623327}, // Acid Plant - Employee Saw Bath Voyager
        {"campaign14_ChompyEnemy", 51623328}, // Acid Plant - Employee Saw Bath Elevator Chompy
        {"campaign14_CarverEnemy (1)", 51623329}, // Acid Plant - Before Garbage Disposal Voyager 1
        {"campaign14_RozaEnemy", 51623330}, // Acid Plant - Before Garbage Disposal Roza
        {"campaign14_ChompyEnemy (1)", 51623331}, // Acid Plant - Before Garbage Disposal Chompy
        {"campaign14_MilkyEnemy (1)", 51623332}, // Acid Plant - Before Garbage Disposal Milky
        {"campaign14_CarverEnemy (3)", 51623333}, // Acid Plant - Before Garbage Disposal Voyager 2
        {"campaign14_BaseEnemy (2)", 51623334}, // Acid Plant - Large Scale Garbage Disposal Experiment
        {"campaign14_LeapyEnemy (1)", 51623335}, // Acid Plant - Large Scale Garbage Disposal Leapy
        {"campaign14_MilkyEnemy (2)", 51623336}, // Acid Plant - Large Scale Garbage Disposal Milky
        {"campaign14_ChompyEnemy (2)", 51623337}, // Acid Plant - First Exit Elevator Chompy
        {"campaign14_LeapyEnemy (2)", 51623338}, // Acid Plant - First Exit Elevator Leapy
        {"campaign14_RozaEnemy (1)", 51623339}, // Acid Plant - First Exit Elevator Roza
        {"campaign14_CarverEnemy (4)", 51623340}, // Acid Plant - Second Exit Elevator Voyager
        {"campaign14_OrangeEnemy (1)", 51623341}, // Acid Plant - Second Exit Elevator Orange
        {"campaign14_ChompyEnemy (3)", 51623342}, // Acid Plant - Rooftop Chompy
        {"campaign14_LeapyEnemy (3)", 51623343}, // Acid Plant - Rooftop Leapy
        {"campaign14_CarverEnemy (5)", 51623344}, // Acid Plant - Rooftop Voyager
        {"campaign14_RozaEnemy (2)", 51623345}, // Acid Plant - Top Balcony Roza
        {"campaign14_MilkyEnemy (3)", 51623346}, // Acid Plant - Top Balcony Milky
        {"campaign14_BaseEnemy (3)", 51623347}, // Acid Plant - Second Balcony Experiment
        {"campaign14_ChompyEnemy (4)", 51623348}, // Acid Plant - Second Balcony Chompy
        {"campaign14_CarverEnemy (6)", 51623349}, // Acid Plant - Second Balcony Voyager
        {"campaign14_LeapyEnemy (4)", 51623350}, // Acid Plant - Third Balcony Leapy
        {"campaign14_MilkyEnemy (4)", 51623351}, // Acid Plant - Third Balcony Milky
        {"campaign14_CarverEnemy (7)", 51623352}, // Acid Plant - Fourth Balcony Voyager
        {"campaign14_OrangeEnemy (2)", 51623353}, // Acid Plant - Fourth Balcony Orange
        {"campaign14_BaseEnemy (4)", 51623354}, // Acid Plant - Below Balcony Experiment
        {"campaign14_RozaEnemy (3)", 51623355}, // Acid Plant - Hot Plate Corridor Roza
        {"campaign14_OrangeEnemy (3)", 51623356}, // Acid Plant - Hot Plate Corridor Orange
        {"campaign14_BaseEnemy (5)", 51623357}, // Acid Plant - Hot Plate Corridor Experiment
        {"campaign14_CarverEnemy (8)", 51623358}, // Acid Plant - Outside Garbage Disposal Voyager
        {"campaign14_MilkyEnemy (5)", 51623359}, // Acid Plant - Outside Garbage Disposal Milky
        {"campaign14_LeapyEnemy (5)", 51623360}, // Acid Plant - Outside Garbage Disposal Leapy
        // the hierarchy of this level is a complete mess
        {"SampleScene_Level/MilkyEnemy (3)", 51623361}, // Trash Containment - Entryway Milky
        {"SampleScene_Demo/BaseEnemy (1)", 51623362}, // Trash Containment - Upper Entryway Hall Experiment
        {"SampleScene_RozaEnemy", 51623363}, // Trash Containment - Upper Entryway Hall Roza
        {"SampleScene_Level/LeapyEnemy", 51623364}, // Trash Containment - Upper Entryway Hall Leapy
        {"SampleScene_RobotEnemy", 51623365}, // Trash Containment - Upper Entryway Hall G4A
        {"SampleScene_CarverEnemy (3)", 51623366}, // Trash Containment - Entryway Dropdown Voyager
        {"SampleScene_VelvetEnemy", 51623367}, // Trash Containment - Entryway Dropdown Velvet
        {"SampleScene_VelvetEnemy (1)", 51623368}, // Trash Containment - Ambush Room Velvet
        {"SampleScene_Level/MilkyEnemy", 51623369}, // Trash Containment - Ambush Room Milky
        {"SampleScene_Level/LeapyEnemy (1)", 51623370}, // Trash Containment - Ambush Room Leapy
        {"SampleScene_AvelynEnemy", 51623371}, // Trash Containment - Ambush Room Chik
        {"SampleScene_IckeEnemy", 51623372}, // Trash Containment - Elevator Ascent Icke 1
        {"SampleScene_AvelynEnemy (1)", 51623373}, // Trash Containment - Elevator Ascent Chik
        {"SampleScene_IckeEnemy (1)", 51623374}, // Trash Containment - Elevator Ascent Icke 2
        {"SampleScene_CarverEnemy (2)", 51623375}, // Trash Containment - Elevator Ascent Voyager
        {"SampleScene_RobotEnemy (1)", 51623376}, // Trash Containment - Elevator Ascent G4A
        {"SampleScene_Level/OrangeEnemy (3)", 51623377}, // Trash Containment - Upper Hallway Orange
        {"SampleScene_Level/MilkyEnemy (1)", 51623378}, // Trash Containment - Upper Hallway Milky
        {"SampleScene_CrystalEnemy", 51623379}, // Trash Containment - Upper Hallway Crystal
        {"SampleScene_Level/LeapyEnemy (2)", 51623380}, // Trash Containment - Upper Hallway Leapy
        {"SampleScene_CrystalEnemy (1)", 51623381}, // Trash Containment - Descent Top Crystal
        {"SampleScene_AvelynEnemy (2)", 51623382}, // Trash Containment - Descent Top Chik
        {"SampleScene_Demo/BaseEnemy (19)", 51623383}, // Trash Containment - Descent Bottom Experiment 1
        {"SampleScene_Level/LeapyEnemy (3)", 51623384}, // Trash Containment - Descent Bottom Leapy
        {"SampleScene_RobotEnemy (2)", 51623385}, // Trash Containment - Descent Bottom G4A
        {"SampleScene_Demo/BaseEnemy (24)", 51623386}, // Trash Containment - Descent Bottom Experiment 2
        {"SampleScene_IckeEnemy (2)", 51623387}, // Trash Containment - Descent Bottom Icke
        {"SampleScene_AvelynEnemy (3)", 51623388}, // Trash Containment - Descent Bottom Chik
        {"SampleScene_Level/MilkyEnemy (5)", 51623389}, // Trash Containment - Descent Bottom Milky
        {"SampleScene_CarverEnemy", 51623390}, // Trash Containment - Descent Bottom Voyager
        {"SampleScene_VelvetEnemy (3)", 51623391}, // Trash Containment - Descent Bottom Velvet
        {"SampleScene_RozaEnemy (2)", 51623392}, // Trash Containment - Descent Bottom Roza
        {"SampleScene_Level/OrangeEnemy (5)", 51623393}, // Trash Containment - Descent Bottom Orange
        {"SampleScene_AnglerEnemy", 51623394}, // Trash Containment - Final Room Dune
        {"SampleScene_IckeEnemy (3)", 51623395}, // Trash Containment - Final Room Icke
        {"SampleScene_Level/MilkyEnemy (2)", 51623396}, // Trash Containment - Final Room Milky
        {"SampleScene_Level/LeapyEnemy (4)", 51623397}, // Trash Containment - Exit Hallway Leapy
        {"SampleScene_CrystalEnemy (2)", 51623398}, // Trash Containment - Exit Hallway Crystal
        {"SampleScene_IckeEnemy (4)", 51623399}, // Trash Containment - Exit Hallway Icke
        {"SampleScene_RobotEnemy (3)", 51623400}, // Trash Containment - Exit Hallway G4A
        {"SampleScene_AvelynEnemy (4)", 51623401}, // Trash Containment - Exit Hallway Chik
        {"SampleScene_CarverEnemy (1)", 51623402}, // Trash Containment - Exit Hallway Voyager
        {"SampleScene_VelvetEnemy (4)", 51623403}, // Trash Containment - Exit Hallway Velvet
        {"SampleScene_Level/OrangeEnemy (10)", 51623404}, // Trash Containment - Exit Hallway Orange
        {"SampleScene_RozaEnemy (3)", 51623405}, // Trash Containment - Exit Hallway Roza
        {"beautyLevel_Level/BaseEnemy", 51623406}, // Belt Dropdown - First Building Experiment
        {"beautyLevel_VelvetEnemy", 51623407}, // Belt Dropdown - First Building Velvet
        {"beautyLevel_AvelynEnemy", 51623408}, // Belt Dropdown - First Building Chik
        {"beautyLevel_Level/OrangeEnemy", 51623409}, // Belt Dropdown - First Building Rooftop Orange
        {"beautyLevel_RobotEnemy", 51623410}, // Belt Dropdown - Second Building Roof G4A
        {"beautyLevel_Level/MilkyEnemy_183", 51623411}, // Belt Dropdown - Second Building Milky
        {"beautyLevel_ShellyEnemy", 51623412}, // Belt Dropdown - Second Building Shelly
        {"beautyLevel_Level/CarverEnemy_181", 51623413}, // Belt Dropdown - Second Building Bottom Floor Voyager
        {"beautyLevel_VelvetEnemy (1)", 51623414}, // Belt Dropdown - Second Building Bottom Floor Velvet
        {"beautyLevel_RozaEnemy", 51623415}, // Belt Dropdown - Second Building Bottom Floor Roza
        {"beautyLevel_OrangeEnemy (2)", 51623416}, // Belt Dropdown - Garbage Disposal Roof Orange
        {"beautyLevel_AnglerEnemy", 51623417}, // Belt Dropdown - Garbage Disposal Roof Dune
        {"beautyLevel_CrystalEnemy", 51623418}, // Belt Dropdown - Garbage Disposal Roof Crystal
        {"beautyLevel_ShellyEnemy (1)", 51623419}, // Belt Dropdown - Garbage Disposal Roof Shelly
        {"beautyLevel_BaronEnemy", 51623420}, // Belt Dropdown - Garbage Disposal Roof Baron
        {"beautyLevel_VelvetEnemy (3)", 51623421}, // Belt Dropdown - Garbage Disposal Dropoff Velvet
        {"beautyLevel_Level/OrangeEnemy (1)", 51623422}, // Belt Dropdown - Garbage Disposal Dropoff Orange
        {"beautyLevel_IckeEnemy (1)", 51623423}, // Belt Dropdown - Garbage Disposal Above Dropoff Icke
        {"beautyLevel_Level/MilkyEnemy_583", 51623424}, // Belt Dropdown - Garbage Disposal Above Dropoff Milky
        {"beautyLevel_RobotEnemy (1)", 51623425}, // Belt Dropdown - Garbage Disposal Above Dropoff G4A
        {"beautyLevel_Level/LeapyEnemy", 51623426}, // Belt Dropdown - Garbage Disposal Second Disposal Leapy
        {"beautyLevel_RozaEnemy (3)", 51623427}, // Belt Dropdown - Garbage Disposal Second Disposal Roza
        {"beautyLevel_IckeEnemy", 51623428}, // Belt Dropdown - Garbage Disposal Second Disposal Icke
        {"beautyLevel_Level/ChompyEnemy (1)", 51623429}, // Belt Dropdown - Garbage Disposal Second Disposal Chompy
        {"beautyLevel_Level/BaseEnemy (1)", 51623430}, // Belt Dropdown - Garbage Disposal Second Disposal Experiment
        {"beautyLevel_VelvetEnemt (2)", 51623431}, // Belt Dropdown - Garbage Disposal Ambush Room Velvet
        {"beautyLevel_Level/CarverEnemy_522", 51623432}, // Belt Dropdown - Garbage Disposal Ambush Room Voyager
        {"beautyLevel_CrystalEnemy (1)", 51623433}, // Belt Dropdown - Garbage Disposal Ambush Room Crystal
        {"beautyLevel_Level/LeapyEnemy (1)", 51623434}, // Belt Dropdown - Garbage Disposal Ambush Room Leapy
        {"beautyLevel_Level/ChompyEnemy (2)", 51623435}, // Belt Dropdown - Garbage Disposal Ambush Room Chompy
        {"beautyLevel_RozaEnemy (1)", 51623436}, // Belt Dropdown - Garbage Disposal Ambush Room Roza
        {"beautyLevel_Level/MilkyEnemy (1)", 51623437}, // Belt Dropdown - Garbage Disposal Ambush Room Milky
        {"beautyLevel_RozaEnemy (2)", 51623438}, // Belt Dropdown - Garbage Disposal Exit Funnel Roza
        {"beautyLevel_AvelynEnemy (1)", 51623439}, // Belt Dropdown - Garbage Disposal Exit Funnel Chik
        {"beautyLevel_Level/MilkyEnemy (2)", 51623440}, // Belt Dropdown - Garbage Disposal Exit Funnel Milky
        {"beautyLevel_Level/CarverEnemy (1)", 51623441} // Belt Dropdown - Garbage Disposal Exit Funnel Voyager
    };
    static void Prefix(BodyScript __instance)
    {
        if (!__instance.isAlive) return; // Death() gets called on every frame after the enemy dies (for some reason?????)
        if (!__instance.isPlayer && !__instance.wasAlly)
        {
            string enemyName = __instance.transform.parent.gameObject.name;
            if (enemyName.Contains("(Clone)")) return; // safeguard against spawned enemies
            string enemyParent;
            try
            {
                enemyParent = __instance.transform.parent.transform.parent.gameObject.name; // a bit of a mess honestly, but it works
            }
            catch
            {
                enemyParent = null;
            }
            string sceneName = SceneManager.GetActiveScene().name;
            string enemyIdentity;
            if (enemyParent != null)
            {
                enemyIdentity = $"{sceneName}_{enemyParent}/{enemyName}";
            }
            else
            {
                enemyIdentity = $"{sceneName}_{enemyName}";
            }
            if (enemyIdentity == "beautyLevel_Level/MilkyEnemy" || enemyIdentity == "beautyLevel_Level/CarverEnemy")
            {
                enemyIdentity = $"{enemyIdentity}_{__instance.transform.parent.GetSiblingIndex()}"; // there are two enemies with this ID. seperate with Sibling Index.
            }
            if (EnemyLocations.TryGetValue(enemyIdentity, out long locID))
            {
                APClientClass.ChecksToSend.Add(locID);
            }
            else
            {
                Startup.Logger.LogError($"Enemy with identifier {enemyIdentity} has no assigned Enemysanity location!");
                APCanvas.EnqueueArchipelagoNotification($"Enemy with identifier {enemyIdentity} has no assigned Enemysanity location!", 3);
            }
        }
    }
}
