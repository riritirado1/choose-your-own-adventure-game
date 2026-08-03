public class Game
{
    public void StartGame()
    {
        // Title screen
        Console.WriteLine("=====================================");
        Console.WriteLine("Welcome to Choose Your Adventure Game");
        Console.WriteLine("=====================================\n");

        // Instantiate Die first (per sequence diagram)
        Die die = new Die();

        Dragon dragon = new Dragon(die);

        // One Merchant for the whole game, so he is still on the south path when a
        // Player who left without buying comes back. He holds no state of his own —
        // what the Player owns lives on the Player — so revisiting is safe.
        Merchant merchant = new Merchant();

        // Language selection shown before Messages dictionary is loaded
        Console.WriteLine("Select language / Selecciona idioma / Choisissez la langue / Scegli la lingua:");
        Console.WriteLine("1. English  2. Espanol  3. Francais  4. Italiano");
        Console.Write("Enter choice: ");
        string? langInput = Console.ReadLine()?.Trim();
        string selectedLanguage = langInput switch
        {
            "2" => "Spanish",
            "3" => "French",
            "4" => "Italian",
            _ => "English"
        };

        // Initialize Messages with selected language (per sequence diagram)

        Messages messages = new Messages();
        messages.SetCurrentLanguage(selectedLanguage);
        messages.ReadDictionary();
        // Display welcome message
        Console.WriteLine();
        Console.WriteLine(messages.GetMessage("welcome"));
        Console.WriteLine();

        // Main menu loop
        bool running = true;
        while (running)
        {
            Console.WriteLine(messages.GetMessage("menu"));
            Console.Write(messages.GetMessage("enter_choice"));
            string? choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                Player player = new Player();
                player.CreateCharacter(messages);

                bool inAdventureMenu = true;
                while (inAdventureMenu)
                {
                    string selectedPath = PromptForPath(messages);

                    if (selectedPath == "exit")
                    {
                        Console.WriteLine(messages.GetMessage("adventure_ends"));
                        running = false;
                        inAdventureMenu = false;
                    }
                    else if (selectedPath == "south")
                    {
                        Console.WriteLine(messages.GetMessage("south_path_narrative"));

                        // Unlike the north branch, the south path does not end the
                        // adventure: the Player returns to the path prompt afterwards.
                        HandleMerchantEncounter(player, merchant, messages);
                    }
                    else if (selectedPath == "north")
                    {
                        HandleDragonEncounter(player, dragon, messages);

                        running = false;
                        inAdventureMenu = false;
                    }
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine(messages.GetMessage("goodbye"));
                running = false;
            }
            else
            {
                Console.WriteLine(messages.GetMessage("invalid"));
            }
        }
    }

    public void EndGame(bool playerWon, bool playerRetreated, Messages messages)
    {
        if (playerRetreated)
            Console.WriteLine(messages.GetMessage("retreat"));
        else if (playerWon)
            Console.WriteLine(messages.GetMessage("victory"));
        else
            Console.WriteLine(messages.GetMessage("defeat"));
    }

    public bool IsValidMenuChoice(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string trimmed = input.Trim();
        return trimmed == "1" || trimmed == "2";
    }

    public bool IsValidPathChoice(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string trimmed = input.Trim().ToLower();
        return trimmed == "n" || trimmed == "north" ||
               trimmed == "s" || trimmed == "south" ||
               trimmed == "e" || trimmed == "exit";
    }

    public bool IsValidCombatChoice(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string trimmed = input.Trim().ToLower();
        return trimmed == "a" || trimmed == "attack" ||
               trimmed == "r" || trimmed == "retreat";
    }

    private string PromptForPath(Messages messages)
    {
        while (true)
        {
            Console.WriteLine(messages.GetMessage("path_prompt_full"));
            Console.Write(messages.GetMessage("enter_choice"));
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "north" || input == "n")
                return "north";

            if (input == "south" || input == "s")
                return "south";

            if (input == "exit" || input == "e")
                return "exit";

            Console.WriteLine(messages.GetMessage("path_invalid"));
        }
    }

    /// <summary>
    /// The Merchant's shop, mirroring HandleDragonEncounter: this owns the console, and
    /// the Merchant itself owns the transaction. Returns when the Player takes their
    /// leave, which puts them back at the path prompt rather than ending the adventure.
    ///
    /// The menu is numbered, matching the main menu, so it needs no parsing code and no
    /// new section in the language data — see ADR-0002.
    /// </summary>
    private void HandleMerchantEncounter(Player player, Merchant merchant, Messages messages)
    {
        Console.WriteLine(messages.GetMessage("merchant_intro"));

        while (true)
        {
            // Checked each time round rather than only on arrival, so buying the last
            // good closes the encounter instead of re-offering a menu that can do
            // nothing. Said plainly, and the Player goes back to the path prompt.
            if (merchant.HasNothingLeftToSell(player))
            {
                Console.WriteLine(messages.GetMessage("merchant_nothing_left"));
                return;
            }

            Console.WriteLine(messages.GetMessage("merchant_wares_header"));
            Console.WriteLine(string.Format(messages.GetMessage("merchant_your_gold"), player.Gold));
            Console.WriteLine(string.Format(
                messages.GetMessage("merchant_option_armor"),
                messages.GetMessage("armor_name"),
                merchant.ArmorPrice,
                merchant.ArmorProtection));
            Console.WriteLine(string.Format(
                messages.GetMessage("merchant_option_enchantment"),
                messages.GetMessage("enchantment_name"),
                merchant.EnchantmentPrice,
                merchant.EnchantmentDamageBonus));
            Console.WriteLine(messages.GetMessage("merchant_option_leave"));
            Console.Write(messages.GetMessage("enter_choice"));

            string? input = Console.ReadLine();

            // Null means the input stream ended, so re-prompting would spin forever.
            if (input == null)
                return;

            string choice = input.Trim();

            if (choice == "1")
            {
                BuyArmor(player, merchant, messages);
                continue;
            }

            if (choice == "2")
            {
                BuyEnchantment(player, merchant, messages);
                continue;
            }

            if (choice == "3")
            {
                Console.WriteLine(messages.GetMessage("merchant_farewell"));
                return;
            }

            // Anything else re-prompts: a typo keeps the Player in the shop rather than
            // ejecting them from it.
            Console.WriteLine(messages.GetMessage("invalid"));
        }
    }

    private void BuyArmor(Player player, Merchant merchant, Messages messages)
    {
        PurchaseOutcome outcome = merchant.SellArmor(player);

        if (outcome == PurchaseOutcome.AlreadyOwned)
        {
            Console.WriteLine(messages.GetMessage("merchant_already_has_armor"));
            return;
        }

        if (outcome == PurchaseOutcome.CannotAfford)
        {
            Console.WriteLine(messages.GetMessage("merchant_cannot_afford"));
            return;
        }

        Console.WriteLine(string.Format(
            messages.GetMessage("merchant_bought_armor"),
            merchant.ArmorPrice,
            messages.GetMessage("armor_name"),
            merchant.ArmorProtection));

        Console.WriteLine(player.Armor!.AsciiArt);
    }

    private void BuyEnchantment(Player player, Merchant merchant, Messages messages)
    {
        PurchaseOutcome outcome = merchant.SellEnchantment(player);

        if (outcome == PurchaseOutcome.NoWeapon)
        {
            Console.WriteLine(messages.GetMessage("merchant_no_weapon"));
            return;
        }

        if (outcome == PurchaseOutcome.AlreadyOwned)
        {
            Console.WriteLine(messages.GetMessage("merchant_already_enchanted"));
            return;
        }

        // A refusal keeps the Player in the shop, where the Armor is still on offer —
        // the Enchantment is the first good a Purse can fail to reach.
        if (outcome == PurchaseOutcome.CannotAfford)
        {
            Console.WriteLine(messages.GetMessage("merchant_cannot_afford"));
            return;
        }

        Console.WriteLine(string.Format(
            messages.GetMessage("merchant_bought_enchantment"),
            merchant.EnchantmentPrice,
            player.DisplayWeaponName(messages),
            player.Weapon!.MaxDamage));

        Console.WriteLine(player.Weapon!.AsciiArt);
    }

    private void HandleDragonEncounter(Player player, Dragon dragon, Messages messages)
    {
        Console.WriteLine(messages.GetMessage("north_path_narrative"));

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(string.Format(messages.GetMessage("dragon_intro"), dragon.Name));
        Console.ResetColor();

        Console.WriteLine(messages.GetMessage("dragon_stats_intro"));
        dragon.DisplayStats(messages);
        while (true)
        {
            Console.WriteLine(messages.GetMessage("dragon_encounter_prompt"));
            Console.Write(messages.GetMessage("enter_choice"));
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "a" || input == "attack")
            {
                Combat combat = new Combat(player, dragon, messages);
                bool playerWon = combat.StartCombat();

                if (combat.PlayerRetreated)
                {
                    return; //combat already handled retreat message
                }
                else
                {
                   EndGame(playerWon, false, messages); 
                }
                
                return;
            }

        if (input == "r" || input == "retreat")
        {
            Console.WriteLine(messages.GetMessage("retreat"));
            return;
        }

        Console.WriteLine(messages.GetMessage("invalid"));
    }
}
}
