using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResinArt.Models;

namespace ResinArt.Data;

/// <summary>
/// بتزرع البيانات الأولية: حساب المدير، الإعدادات، الأقسام، المنتجات، السلايدر، خطوات التصنيع، الأسئلة الشائعة وآراء العملاء.
/// بتشتغل مرة واحدة بس: لو لقيت الداتا موجودة مش بتعيد زرعها.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var config = services.GetRequiredService<IConfiguration>();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // حساب المدير بيجي من appsettings (SeedAdmin) عشان تقدر تغيّره من غير كود.
        var adminEmail = config["SeedAdmin:Email"] ?? "admin@lam3etraml.com";
        var adminPassword = config["SeedAdmin:Password"] ?? "Lam3etRaml@2026";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "أحمد سعيد شاكر",
                PhoneNumber = "01000000000",
                CreatedAt = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
        else if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        await SeedSettingsAsync(db);

        if (await db.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "لوحات البحر", NameEn = "Sea paintings", Slug = "sea-paintings", SortOrder = 1, IconKey = "waves",
                ImageUrl = "/images/categories/sea.jpg",
                ShortDescription = "موج متجمد في الريزن، بأعماق بتتغير مع الضوء.",
                Description = "كل لوحة بحر بتتصب على طبقات: طبقة العمق الغامق، طبقة الموجة، وبعدها الرغوة البيضاء اللي بتتعمل بالهيت جن. النتيجة إن اللوحة بتلمع زي سطح مية ساكن، وبتشوف فيها عمق مختلف كل ما تتفرج عليها من زاوية." },
            new() { Name = "ساعات الجيود", NameEn = "Geode clocks", Slug = "geode-clocks", SortOrder = 2, IconKey = "clock",
                ImageUrl = "/images/categories/geode.jpg",
                ShortDescription = "ساعة حائط بعروق ذهبية وماكينة صامتة.",
                Description = "قرص ريزن على شكل شريحة جيود طبيعية، بعروق ذهب وأحجار كريستال، وماكينة صامتة مش بتعمل صوت في الليل. بتتفصل بالمقاس اللي يناسب حيطة عندك." },
            new() { Name = "صواني التقديم", NameEn = "Serving trays", Slug = "serving-trays", SortOrder = 3, IconKey = "tray",
                ImageUrl = "/images/categories/trays.jpg",
                ShortDescription = "رخام وجيود بمقابض معدنية، للضيافة أو الديكور.",
                Description = "صواني بتتحمل الاستخدام اليومي: الريزن بيتصب بطبقات سميكة ومقاوم للحرارة المعتادة، والمقابض معدنية مطلية. تنفع للضيافة، أو تتحط على التسريحة كقطعة ديكور." },
            new() { Name = "تابلوهات المناسبات", NameEn = "Occasion frames", Slug = "occasion-frames", SortOrder = 4, IconKey = "frame",
                ImageUrl = "/images/categories/frames.jpg",
                ShortDescription = "صور وورد مجفف واسم وتاريخ، هدية بتفضل.",
                Description = "قرص ريزن شفاف بيحفظ صورة شخصية أو باقة ورد مجفف، مع الاسم والتاريخ محفورين. بتتبعت بعلبة هدية وحامل خشبي، وجاهزة للإهداء من غير أي تجهيز منك." },
            new() { Name = "إكسسوارات وميداليات", NameEn = "Accessories and medals", Slug = "accessories", SortOrder = 5, IconKey = "sparkle",
                ImageUrl = "/images/categories/accessories.jpg",
                ShortDescription = "قلادات وميداليات مفاتيح بالورد ورقائق الذهب.",
                Description = "قطع صغيرة بتتشال معاك: قلادات، حلقان، ميداليات مفاتيح، ودفاتر مغلفة بالريزن. الورد المجفف ورقائق الذهب محبوسين جوّا القطعة، فمش بيتغير لونهم مع الوقت." },
            new() { Name = "مجسمات جوز الهند", NameEn = "Coconut pieces", Slug = "coconut-pieces", SortOrder = 6, IconKey = "shell",
                ImageUrl = "/images/categories/coconut.jpg",
                ShortDescription = "قطعة فنية واحدة بس، مصبوبة جوه قشرة جوز هند.",
                Description = "قشرة جوز هند طبيعية بتتحول لمشهد شاطئ: رمل، موج، وطحالب خضراء محبوسة في الريزن. كل قشرة بشكلها، فكل قطعة بتطلع لوحدها ومفيش نسخة تانية منها." },
            new() { Name = "ألعاب الطاولة", Slug = "games", SortOrder = 7, IconKey = "chess",
                ImageUrl = "/images/categories/games.jpg",
                NameEn = "Tabletop games",
                ShortDescription = "شطرنج، طاولة، داما، ديمينو، وزهر — كلهم ريزن.",
                ShortDescriptionEn = "Chess, backgammon, checkers, dominoes and dice, all in resin.",
                Description = "كل الألعاب اللي بتتصب من الريزن: لوح شطرنج، طاولة (باكجامون)، داما، ديمينو، وطقم زهر وعلب كوتشينة. الألواح بتتصب بطبقات وتتشطب يدويًا لحد ما تبقى مستوية تمامًا، والعروق الذهبية أو الفضية ورق معدن حقيقي. الاسم بيتحفر على الحافة لو حبيت.",
                DescriptionEn = "Everything we pour for the table: chess, backgammon, checkers, dominoes, dice and card boxes. Boards are poured in layers and hand-flattened until dead flat, with real metal leaf for the gold or silver inlay. A name can be engraved on the edge." },
            new() { Name = "الطربيزات", Slug = "tables", SortOrder = 8, IconKey = "table",
                ImageUrl = "/images/categories/tables.jpg",
                NameEn = "Tables",
                ShortDescription = "ريفر تيبل وطرابيزات جانبية، خشب وريزن.",
                ShortDescriptionEn = "River tables and side tables in wood and resin.",
                Description = "قطع كبيرة بتتصنع بالطلب: خشب طبيعي بيتشق ويتحط بينه ريزن بلون تختاره، وبعدها بيتصنفر ويتدهن بطبقة حماية. كل لوح خشب شكله مختلف، فمفيش طرابيزة زي التانية.",
                DescriptionEn = "Large made-to-order pieces: solid wood is split open and the gap poured with resin in the colour you choose, then sanded and sealed. Every slab is different, so no two tables are the same." },
            new() { Name = "مرايات وقطع مضيئة", Slug = "mirrors-lit", SortOrder = 9, IconKey = "mirror",
                ImageUrl = "/images/categories/mirrors.jpg",
                NameEn = "Mirrors and lit pieces",
                ShortDescription = "مرايات بإطار ريزن، وقطع حائط بإضاءة دافية.",
                ShortDescriptionEn = "Resin-framed mirrors and warm lit wall pieces.",
                Description = "إطار الريزن بيتصب حوالين المراية، وبعدها بيتحط شريط إضاءة دافي جوه الإطار. القطعة بتبان مختلفة تمامًا في النور الهادي: العمق بيرجع لورا والإطار بيلمع. المقاسات بتتفصل على مقاس الحيط عندك.",
                DescriptionEn = "The resin frame is poured around the mirror, then a warm LED strip goes inside it. The piece changes completely in low light: the depth falls away and the frame catches the glow. Sizes are made to your wall." }
        };
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();

        var sea = categories[0]; var geode = categories[1]; var trays = categories[2];
        var frames = categories[3]; var acc = categories[4]; var coconut = categories[5];
        var chess = categories[6]; var tables = categories[7]; var mirrors = categories[8];

        var products = new List<Product>
        {
            P("لوحة المد والجزر", "lawhat-almad-wal-jazr", sea, 1850, 1,
                "لوحة بحر بموجة بيضاء وعمق فيروزي، بتلمع كأنها مية حقيقية.",
                "اللوحة بتتصب على تلات طبقات، وكل طبقة بتستنى يوم كامل تجف قبل اللي بعدها. الموجة اللي في النص بتتعمل بهيت جن على الريزن الطري، فبتطلع طبيعية مش مرسومة. المقاس الصغير مناسب لحيطة صغيرة أو مدخل شقة، والكبير بيبقى نقطة الجذب في أي أوضة.",
                "ريزن إيبوكسي عالي الجودة، خشب MDF مغلف، طبقة حماية UV.",
                new[] { ("60×23 سم", 1850m), ("60×40 سم", 3200m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("فيروزي", "#087E8B"), ("أخضر بحري", "#2E8B57") },
                new[] { "sea-tide.jpg", "sea-tide-2.jpg" }, featured: true),

            P("لوحة الموجة العميقة", "lawhat-almawja-al-aamiqa", sea, 1850, 2,
                "أزرق غامق بموجة واحدة قوية، للحيطات اللي بتحب الهدوء.",
                "درجات الأزرق الغامق بتتعمل بخلط تدريجي، والموجة بتطلع من تحت لأعلى. اللوحة بتغير شكلها حسب نور الأوضة: في النور الصفرا بتدفى، وفي نور النهار بتبقى أعمق.",
                "ريزن إيبوكسي، ألوان بيجمنت مقاومة للضوء، خشب مغلف.",
                new[] { ("60×23 سم", 1850m), ("60×40 سم", 3200m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("أزرق ليلي", "#123A5A") },
                new[] { "sea-deep.jpg", "sea-deep-2.jpg" }),

            P("لوحة الشاطئ الهادئ", "lawhat-alshati-alhadi", sea, 1850, 3,
                "موج خفيف ورغوة على حافة اللوحة، بحس الشاطئ الصبح.",
                "بتتصب بطبقة رمل حقيقية على الحافة، وبعدها الموجة الشفافة، وبعدها الرغوة. مناسبة جدًا لغرفة النوم أو أوضة السفرة، وبتدي إحساس بحر من غير ما تحتاج ديكور تاني.",
                "ريزن إيبوكسي، رمل طبيعي مغسول، طبقة حماية.",
                new[] { ("60×23 سم", 1850m), ("60×40 سم", 3200m) },
                new[] { ("فيروزي", "#087E8B"), ("رملي", "#E6D3B3") },
                new[] { "sea-calm.jpg", "sea-calm-2.jpg" }, featured: true),

            P("لوحة الفيروز", "lawhat-alfayruz", sea, 1850, 4,
                "فيروزي فاتح بعروق بيضاء، أخف لوحة في المجموعة.",
                "لوحة بتفتح المكان. العروق البيضاء بتتعمل بحركة اليد قبل ما الريزن يجف، فمفيش عرقين متشابهين. بتحتاج حيطة مش قدامها شمس مباشرة عشان اللون يفضل زي ما هو.",
                "ريزن إيبوكسي، بيجمنت فيروزي، خشب مغلف.",
                new[] { ("60×23 سم", 1850m), ("60×40 سم", 3200m) },
                new[] { ("فيروزي", "#087E8B"), ("أبيض لؤلؤي", "#FAF7F2") },
                new[] { "sea-turquoise.jpg", "sea-turquoise-2.jpg" }),

            P("لوحة الأزرق الملكي", "lawhat-alazraq-almalki", sea, 1850, 5,
                "أزرق ملكي عميق بعروق ذهبية رقيقة.",
                "لمسة الذهب بتتعمل بورق ذهب حقيقي على السطح، وبتتحبس تحت طبقة الريزن الأخيرة. اللوحة دي بتليق على حيطة غامقة أو أوضة مكتب، وبتدي إحساس فخم من غير مبالغة.",
                "ريزن إيبوكسي، ورق ذهب، خشب مغلف، طبقة UV.",
                new[] { ("60×23 سم", 1850m), ("60×40 سم", 3200m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("ذهبي", "#C8963E") },
                new[] { "sea-royal.jpg", "sea-royal-2.jpg" }),

            P("ساعة الجيود الزمردية", "saaat-algeode-almazmorda", geode, 2400, 6,
                "ساعة حائط بشكل شريحة جيود، أخضر زمردي بعروق ذهب.",
                "القرص بيتصب في قالب سيليكون، وبعدين بيتشطب ويلمع على مراحل لحد ما يبقى سطح زجاجي. الماكينة صامتة تمامًا، وبتاخد بطارية AA بتعيش حوالي سنة.",
                "ريزن إيبوكسي، عروق ذهب، ماكينة كوارتز صامتة.",
                new[] { ("قطر 35 سم", 2400m), ("قطر 45 سم", 3400m) },
                new[] { ("زمردي", "#1FBF8A"), ("أزرق ليلي", "#123A5A") },
                new[] { "clock-emerald.jpg", "clock-emerald-2.jpg" }, featured: true, allowPhoto: false),

            P("ساعة الجيود الذهبية", "saaat-algeode-alzahabia", geode, 2400, 7,
                "قرص أزرق بعروق ذهب ووسط كريمي، زي شريحة حجر طبيعي.",
                "أكثر موديل بنشتغل عليه. العروق الذهبية بتتعمل يدويًا واحدة واحدة، والوسط بياخد لمسة رمل كريمي. بتتفصل بالمقاس اللي تحتاجه، وبنبعت معاها البطارية.",
                "ريزن إيبوكسي، ورق ذهب، ماكينة صامتة، بطارية AA.",
                new[] { ("قطر 35 سم", 2400m), ("قطر 45 سم", 3400m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("كريمي", "#FAF7F2") },
                new[] { "clock-gold.jpg", "clock-gold-2.jpg" }),

            P("ساعة الأميثيست", "saaat-alamethyst", geode, 2400, 8,
                "بنفسجي جيود بكريستالات، للحيطات الجريئة.",
                "اللون البنفسجي بيتعمل بخلط بيجمنت شفاف مع طبقة كريستال في النص. القطعة دي بتلفت النظر، فالأحسن تتحط لوحدها على حيطة فاضية.",
                "ريزن إيبوكسي، كريستالات زجاجية، ماكينة صامتة.",
                new[] { ("قطر 35 سم", 2400m), ("قطر 45 سم", 3400m) },
                new[] { ("بنفسجي", "#6B4E9B"), ("أزرق ليلي", "#123A5A") },
                new[] { "clock-amethyst.jpg", "clock-amethyst-2.jpg" }),

            P("ساعة الحائط الصامتة", "saaat-alhait-alsamta", geode, 2400, 9,
                "ساعة بسيطة بلمسة ذهب، تنفع أي مكان.",
                "أهدى تصميم عندنا: قرص فاتح بعقارب ذهبية وأرقام مطبوعة. مناسبة للمكاتب وللمساحات اللي فيها ديكور كتير، مش بتحتاج مكان مخصص.",
                "ريزن إيبوكسي، عقارب معدنية مطليه، ماكينة صامتة.",
                new[] { ("قطر 35 سم", 2400m), ("قطر 45 سم", 3400m) },
                new[] { ("عاجي", "#FAF7F2"), ("ذهبي", "#C8963E") },
                new[] { "clock-minimal.jpg", "clock-minimal-2.jpg" }),

            P("صينية الرخام الذهبي", "siniat-alrukhham-alzahabia", trays, 950, 10,
                "صينية رخام أبيض بعروق ذهب ومقابض معدنية.",
                "بتنفع للضيافة وللتقديم على السفرة. السطح مقاوم للحرارة المعتادة وللتنظيف بقطعة قماش مبلولة، بس مش للميكروويف ولا لغسالة الأطباق. المقابض مطليه ذهبي أو فضي حسب اختيارك.",
                "ريزن إيبوكسي، بيجمنت رخامي، مقابض معدنية مطليه.",
                new[] { ("دائري 30 سم", 950m), ("مستطيل 40×25 سم", 1250m) },
                new[] { ("رخام أبيض", "#EDE7DC"), ("ذهبي", "#C8963E"), ("أسود مطفي", "#22201D") },
                new[] { "tray-marble.jpg", "tray-marble-2.jpg" }, featured: true, allowPhoto: false),

            P("صينية الموجة", "siniat-almawja", trays, 950, 11,
                "صينية بمشهد موج أزرق، زي قطعة بحر على الترابيزة.",
                "بتتصب بنفس تقنية لوحات البحر بس على مسطح صغير، فالموجة بتطلع مركزة أكتر. بتدي لمسة بحر لأي سفرة أو ركنة.",
                "ريزن إيبوكسي، بيجمنت أزرق، مقابض معدنية.",
                new[] { ("دائري 30 سم", 950m), ("مستطيل 40×25 سم", 1250m) },
                new[] { ("فيروزي", "#087E8B"), ("أزرق ملكي", "#0B3954") },
                new[] { "tray-wave.jpg", "tray-wave-2.jpg" }),

            P("صينية الأزهار", "siniat-alazhar", trays, 950, 12,
                "صينية خشب وريزن بالورد المجفف محبوس جوّاها.",
                "الورد بيتجفف طبيعيًا أسبوعين قبل ما يتحط في الريزن، عشان اللون يثبت. الصينية دي بتتحط للعرض أكتر ما بتستخدم، لأن سطحها فيه نتوءات خفيفة من الورد نفسه.",
                "خشب طبيعي، ريزن إيبوكسي، ورد مجفف طبيعي.",
                new[] { ("دائري 30 سم", 950m), ("مستطيل 40×25 سم", 1250m) },
                new[] { ("وردي باستيل", "#F3C6D3"), ("عاجي", "#FAF7F2") },
                new[] { "tray-floral.jpg", "tray-floral-2.jpg" }),

            P("صينية الجيود المستديرة", "siniat-algeode-almstadeera", trays, 950, 13,
                "صينية جيود بأزرق وذهبي، شكلها زي حجر مقطوع.",
                "أكثر صينية بتتطلب للهدايا. بتتصب في قالب دائري وبعدين بتتشطب يدويًا، والمقابض بتتركب بعد ما الريزن يجف تمامًا عشان تمسك كويس.",
                "ريزن إيبوكسي، عروق ذهب، مقابض معدنية.",
                new[] { ("دائري 30 سم", 950m), ("مستطيل 40×25 سم", 1250m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("ذهبي", "#C8963E") },
                new[] { "tray-geode.jpg", "tray-geode-2.jpg" }),

            P("تابلو الورد المجفف", "tablo-alward-almujaffaf", frames, 850, 14,
                "تابلو ريزن شفاف بورد مجفف، مع إمكانية إضافة صورة.",
                "التصميم بيجمع بين الورد المجفف الطبيعي وصورة صغيرة في النص. الريزن الشفاف بيحفظ الورد من الرطوبة والأتربة، فاللون بيفضل ثابت لسنين.",
                "ريزن إيبوكسي شفاف، ورد مجفف طبيعي، حامل خشبي.",
                new[] { ("قطر 20 سم", 850m), ("قطر 25 سم", 1150m) },
                new[] { ("وردي باستيل", "#F3C6D3"), ("عاجي", "#FAF7F2"), ("ذهبي", "#C8963E") },
                new[] { "frame-rose.jpg", "frame-rose-2.jpg" }, featured: true, allowPhoto: true),

            P("تابلو الذكرى", "tablo-alzikra", frames, 850, 15,
                "تابلو بورد مجفف وصورة، للذكريات اللي مش عايز تنساها.",
                "بنحط الصورة في النص والورد حواليها، والاسم والتاريخ بيتحفروا على الحافة. مناسب للخطوبة والجواز والذكريات العائلية.",
                "ريزن إيبوكسي، ورد مجفف، نقش ليزر، حامل خشبي.",
                new[] { ("قطر 20 سم", 850m), ("قطر 25 سم", 1150m) },
                new[] { ("عاجي", "#FAF7F2"), ("ذهبي", "#C8963E") },
                new[] { "frame-memory.jpg", "frame-memory-2.jpg" }, allowPhoto: true),

            P("تابلو الأزهار المعلقة", "tablo-alazhar-almuallaqa", frames, 850, 16,
                "سلسلة تابلوهات صغيرة معلقة، كل واحد بزهرة.",
                "بتتباع كطقم من تلات قطع بتحكي قصة واحدة. كل قطعة بتتحط على خيط أو حامل، وبتتجمع بأي ترتيب تحبه.",
                "ريزن إيبوكسي، ورد مجفف، حوامل معدنية.",
                new[] { ("قطر 20 سم", 850m), ("قطر 25 سم", 1150m) },
                new[] { ("وردي باستيل", "#F3C6D3"), ("عاجي", "#FAF7F2") },
                new[] { "frame-hanging.jpg", "frame-hanging-2.jpg" }, allowPhoto: false),

            P("تابلو الحب", "tablo-alhub", frames, 850, 17,
                "تابلو بسيط بورد وورق مضغوط، للهدايا السريعة.",
                "أبسط تصميم في مجموعة التابلوهات، وبيتنفذ في أسبوع واحد. مناسب لهدايا عيد الحب وعيد الميلاد، وبيتبعت في علبة هدية جاهزة.",
                "ريزن إيبوكسي، ورد مضغوط، حامل خشبي.",
                new[] { ("قطر 20 سم", 850m), ("قطر 25 سم", 1150m) },
                new[] { ("وردي باستيل", "#F3C6D3"), ("أحمر خفيف", "#D98AA3") },
                new[] { "frame-love.jpg", "frame-love-2.jpg" }, allowPhoto: true),

            P("قلادة الأزهار", "qiladat-alazhar", acc, 350, 18,
                "قلادة ريزن شفافة بزهرة محبوسة، بسلسلة معدنية.",
                "الزهرة بتتجفف الأول وبعدين بتتحط في القالب. القلادة خفيفة جدًا (أقل من 10 جرام)، والسلسلة استانلس مش بيسمر.",
                "ريزن إيبوكسي، ورد مجفف، سلسلة استانلس.",
                new[] { ("قطعة فردية", 350m), ("طقم هدايا (3 قطع)", 900m) },
                new[] { ("ذهبي", "#C8963E"), ("فضي", "#C0C0C0"), ("أخضر", "#2E8B57") },
                new[] { "necklace-green.jpg", "necklace-green-2.jpg" }),

            P("ميدالية الورد الذهبية", "midaliat-alward-alzahabia", acc, 350, 19,
                "ميدالية مفاتيح بالورد المجفف ورقائق الذهب.",
                "ميدالية بتتجمع من طبقتين: الورد ورقائق الذهب في النص، وطبقة شفافة فوقهم. بتتبعت في كيس هدية صغير، وبتنفع كهدية تذكارية في الأفراح.",
                "ريزن إيبوكسي، ورد مجفف، رقائق ذهب، حلقة معدنية.",
                new[] { ("قطعة فردية", 350m), ("طقم هدايا (3 قطع)", 900m) },
                new[] { ("ذهبي", "#C8963E"), ("عاجي", "#FAF7F2") },
                new[] { "medal-gold.jpg", "medal-gold-2.jpg" }, featured: true),

            P("قلادة القمر", "qiladat-alqamar", acc, 350, 20,
                "قلادة بشكل هلال، بلمعة فضية أو ذهبية.",
                "قطعة صغيرة بتتصب في قالب هلال. اللمعة بتتعمل بطبقة بودرة معدنية تحت الريزن، فبتبان زي معدن مصقول.",
                "ريزن إيبوكسي، بودرة معدنية، سلسلة استانلس.",
                new[] { ("قطعة فردية", 350m), ("طقم هدايا (3 قطع)", 900m) },
                new[] { ("فضي", "#C0C0C0"), ("ذهبي", "#C8963E") },
                new[] { "necklace-moon.jpg", "necklace-moon-2.jpg" }),

            P("ميدالية الورد الجاف", "midaliat-alward-aljaff", acc, 350, 21,
                "ميدالية بلون العنبر والورد الجاف، دافية في إيدك.",
                "درجة العنبر دي بتطلع من الريزن نفسه مع تعرضه للضوء، مش من صبغة. كل قطعة بتختلف درجة لونها شوية، وده المقصود.",
                "ريزن إيبوكسي، ورد مجفف، حلقة معدنية.",
                new[] { ("قطعة فردية", 350m), ("طقم هدايا (3 قطع)", 900m) },
                new[] { ("عنبر", "#B5752F"), ("ذهبي", "#C8963E") },
                new[] { "medal-rose.jpg", "medal-rose-2.jpg" }),

            P("مجسم الشاطئ في جوز الهند", "mujassam-alshati-fi-jawz-alhind", coconut, 1450, 22,
                "قشرة جوز هند طبيعية جوّاها مشهد شاطئ كامل.",
                "قشرة جوز هند حقيقية بتنضف وبتتجفف، وبعدين بيتصب فيها الريزن على طبقات: رمل، موج شفاف، وطحالب خضراء. القطعة بتتحط على قاعدة خشبية، وكل واحدة ليها شكل القشرة بتاعها.",
                "قشرة جوز هند طبيعية، ريزن إيبوكسي، رمل، طحالب محفوظة، قاعدة خشب.",
                new[] { ("قطعة واحدة", 1450m) },
                new[] { ("شاطئ فيروزي", "#087E8B"), ("غروب", "#E2A76F") },
                new[] { "coconut-beach.jpg", "coconut-beach-2.jpg" }, featured: true, allowPhoto: false),

            P("مجسم الجوزة الفيروزية", "mujassam-aljawza-alfayruzia", coconut, 1450, 23,
                "جوزة فيروزية بموجة واحدة، زي حتة بحر في كف إيدك.",
                "بتتصب بموجة واحدة قوية وطبقة شفافة سميكة فوقها. بتليق على مكتب أو رف كتب، وبتدي إحساس بحر من غير مساحة كبيرة.",
                "قشرة جوز هند، ريزن إيبوكسي، قاعدة خشب.",
                new[] { ("قطعة واحدة", 1450m) },
                new[] { ("شاطئ فيروزي", "#087E8B"), ("أزرق ملكي", "#0B3954") },
                new[] { "coconut-turquoise.jpg", "coconut-turquoise-2.jpg" }, allowPhoto: false),

            P("مجسم الطحالب الخضراء", "mujassam-altahalub-alkhadra", coconut, 1450, 24,
                "جوزة بطحالب خضراء وصدف، أقرب للطبيعة.",
                "أكثر قطعة فيهم قربًا للشكل الطبيعي: طحالب محفوظة وصدف صغير ورمل. بتنفع لحد يحب الديكور الطبيعي أكتر من الألوان القوية.",
                "قشرة جوز هند، ريزن إيبوكسي، طحالب، صدف، قاعدة خشب.",
                new[] { ("قطعة واحدة", 1450m) },
                new[] { ("أخضر طبيعي", "#4B7F52"), ("رملي", "#E6D3B3") },
                new[] { "coconut-moss.jpg", "coconut-moss-2.jpg" }, allowPhoto: false),

            P("طقم شطرنج ريزن — لوح 40×40", "chess-set-40", chess, 4900, 25,
                "لوح شطرنج ريزن بعروق ذهب واسم محفور، لوح لوحده أو مع القطع.",
                "اللوح بيتصب في قالب مربع بطبقة شفافة سميكة، وبعدها بيتشطب على أربع مراحل لحد ما يبقى مستوي تمامًا والقطع تتحرك عليه بسلاسة. العروق الذهبية بتتعمل ورق معدن حقيقي تحت الطبقة الأخيرة، والاسم بيتحفر على الحافة بخط بسيط. بيتباع لوح لوحده أو مع طقم قطع كامل بصندوق تخزين.",
                "ريزن إيبوكسي، ورق ذهب أو فضة، خشب MDF مغلف، صندوق تخزين خشب للقطع.",
                new[] { ("لوح 40×40 (بدون قطع)", 4900m), ("لوح 40×40 مع القطع", 6400m), ("لوح 50×50 مع القطع", 7500m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("زمردي", "#1FBF8A"), ("رخام أبيض", "#EDE7DC") },
                new[] { "chess-gold.jpg", "chess-gold-2.jpg" }, featured: true, allowPhoto: false, madeToOrder: true, leadDays: 21),

            P("طقم شطرنج فاخر 50×50", "chess-set-50", chess, 7500, 26,
                "لوح كبير 50×50 بقطع عنبرية وعروق فضة.",
                "المقاس الكبير بيدي مساحة أريح للعب، وبيتناسب مع طرابيزة صالون. القطع بتيجي في صندوق خشب مبطّن، واللوح بيتحط على حامل جلد اختياري. التنفيذ بياخد حوالي تلات أسابيع لأن الطبقات سميكة وكل واحدة بتجف لوحدها.",
                "ريزن إيبوكسي، عروق فضة، قطع خشب وريزن، صندوق تخزين مبطّن.",
                new[] { ("لوح 50×50 مع القطع", 7500m), ("لوح 50×50 مع القطع والحامل", 8400m) },
                new[] { ("عنبر", "#B5752F"), ("أزرق ليلي", "#123A5A"), ("رخام أبيض", "#EDE7DC") },
                new[] { "chess-amber.jpg", "chess-amber-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 25),

            P("لوح شطرنج خشب وريزن", "chess-board-wood", chess, 4200, 27,
                "خشب طبيعي وريزن شفاف، لوح بيتعلق على الحيطة كمان.",
                "ده اللوح اللي بيجمع بين الشغل الخشبي والريزن: مربعات الخشب الطبيعية مع مربعات ريزن شفافة، والحافة بتتشطب بشكل يدوي. لو حبيت، بنضيف حلقة تعليق في الضهر عشان يتعلق على الحيطة لما ميكونش مستخدم.",
                "خشب زان طبيعي، ريزن إيبوكسي شفاف، حلقة تعليق معدنية.",
                new[] { ("لوح 40×40 (بدون قطع)", 4200m), ("لوح 40×40 مع القطع", 5600m) },
                new[] { ("خشب طبيعي", "#B98B5E"), ("أسود مطفي", "#22201D") },
                new[] { "chess-wood.jpg", "chess-wood-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 18),

            P("طرابيزة ريفر 100×50", "river-table-100", tables, 18500, 28,
                "خشب طبيعي وريزن فيروزي بين الشقين، طرابيزة قهوة للصالون.",
                "لوح خشب طبيعي بيتشق طوليًا، وبعدها بيتصب الريزن في الفراغ بلون تختاره. بعد التجفيف بيتصنفر على مراحل ويتدهن بطبقة حماية ضد الماء والحرارة المعتادة. الأرجل معدنية أو خشب حسب اختيارك، وبتتفك للشحن. القطعة بتتصنع بالطلب وبتاخد من 4 لـ 6 أسابيع.",
                "خشب طبيعي (زان أو أكاسيا)، ريزن إيبوكسي، أرجل معدنية مطليه أو خشب.",
                new[] { ("100×50 سم", 18500m), ("120×60 سم", 24000m) },
                new[] { ("فيروزي", "#087E8B"), ("أزرق ملكي", "#0B3954"), ("شفاف", "#EDE7DC") },
                new[] { "table-river.jpg", "table-river-2.jpg" }, featured: true, allowPhoto: false, madeToOrder: true, leadDays: 35),

            P("طرابيزة جانبية 45×45", "side-table-45", tables, 9500, 29,
                "طرابيزة جانبية صغيرة، خشب وريزن، تنفع جنب الكنبة.",
                "نفس تقنية الريفر بس على مساحة صغيرة، فبتنفع جنب كنبة أو سرير. الوزن خفيف نسبيًا فبتتحرك بسهولة، والأرجل بتتركب بمسامير قابلة للفك. مدة التنفيذ حوالي 3 أسابيع.",
                "خشب طبيعي، ريزن إيبوكسي، أرجل معدنية.",
                new[] { ("45×45 سم", 9500m) },
                new[] { ("فيروزي", "#087E8B"), ("زمردي", "#1FBF8A"), ("رملي", "#E6D3B3") },
                new[] { "table-side.jpg", "table-side-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 21),

            P("طرابيزة قهوة 110×60", "coffee-table-110", tables, 21500, 30,
                "طرابيزة قهوة كبيرة بلمسة ريفر، للصالون الواسع.",
                "المقاس ده بياخد مساحة صالون كاملة، والريزن بيمشي في نص اللوح كأنه نهر. سطحها بيتدهن بطبقة نهائية مقاومة للماء، وبينفع تتحط عليها أكواب ومجات عادية من غير حماية إضافية.",
                "خشب طبيعي، ريزن إيبوكسي، أرجل معدنية سوداء مطليه.",
                new[] { ("110×60 سم", 21500m), ("120×60 سم", 24000m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("فيروزي", "#087E8B"), ("أسود مطفي", "#22201D") },
                new[] { "table-coffee.jpg", "table-coffee-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 35),

            P("مراية دائرية بإطار ريزن", "mirror-round", mirrors, 4200, 31,
                "مراية دائرية وإطار ريزن بعروق ذهب، بلمسة إضاءة دافية.",
                "الإطار بيتصب في قالب دائري حوالين المراية نفسها، فمفيش فواصل ولا بروز. شريط الإضاءة الدافي بيتحط في الضهر وبيتغذى من بطارية أو كهرباء حسب اختيارك. المقاس الأساسي 60 سم، وبنعمل أي مقاس تطلبه.",
                "ريزن إيبوكسي، مراية زجاج، شريط LED دافي 3000K، بطارية أو محول.",
                new[] { ("قطر 60 سم", 4200m), ("قطر 80 سم", 5600m) },
                new[] { ("ذهبي", "#C8963E"), ("أزرق ملكي", "#0B3954"), ("زمردي", "#1FBF8A") },
                new[] { "mirror-round.jpg", "mirror-round-2.jpg" }, featured: true, allowPhoto: false, madeToOrder: true, leadDays: 18),

            P("مراية بعمق لا نهائي", "mirror-infinity", mirrors, 6500, 32,
                "قطعة مراية بعمق لا نهائي وإضاءة، بتبان زي نفق من النور.",
                "مرايتين متقابلين وطبقة ريزن نص شفافة بينهم، والإضاءة على الحافة بتتكرر جوه القطعة لبعد مالا نهاية. بتشتغل بمحول كهرباء أو بطارية قابلة للشحن، وليها مفتاح لمس. القطعة دي بتلفت النظر، فالأحسن تتحط لوحدها على حيطة فاضية.",
                "مرايا زجاج، ريزن إيبوكسي، شريط LED، مفتاح لمس، محول.",
                new[] { ("قطر 50 سم", 6500m), ("قطر 70 سم", 8900m) },
                new[] { ("دافي", "#E0B24A"), ("أزرق بارد", "#087E8B") },
                new[] { "mirror-infinity.jpg", "mirror-infinity-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 21),

            P("مراية مقوسة للحيطة", "mirror-arch", mirrors, 5200, 33,
                "مراية بشكل قوس بإطار ريزن، للمدخل أو الحمام.",
                "الشكل المقوس بيتعمل في قالب مخصص، والإطار بيتصب بطبقة سميكة عشان يتحمل. بتتحط على الحيطة بمثبتات مخفية، وبتنفع في المدخل أو فوق التسريحة.",
                "ريزن إيبوكسي، مراية زجاج، مثبتات مخفية.",
                new[] { ("60×90 سم", 5200m), ("70×110 سم", 6800m) },
                new[] { ("رخام أبيض", "#EDE7DC"), ("أسود مطفي", "#22201D"), ("ذهبي", "#C8963E") },
                new[] { "mirror-arch.jpg", "mirror-arch-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 20),

            P("قطعة حائط مضيئة", "lit-wall-piece", mirrors, 3900, 34,
                "قطعة حائط ريزن بإضاءة دافية مخفية جوه الإطار.",
                "لوحة ريزن بإطار سميك، وشريط إضاءة مخفي في الضهر بيرمي نور دافي على الحيطة. بتشتغل ببطارية (حوالي 30 ساعة) أو بمحول. مناسبة للمداخل وللممرات اللي مش فيها كهرباء.",
                "ريزن إيبوكسي، شريط LED دافي، بطارية أو محول، إطار خشب.",
                new[] { ("40×60 سم", 3900m), ("50×70 سم", 4900m) },
                new[] { ("فيروزي", "#087E8B"), ("ذهبي", "#C8963E"), ("وردي باستيل", "#F3C6D3") },
                new[] { "mirror-lit.jpg", "mirror-lit-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 14),

            P("طاولة (باكجامون) ريزن", "backgammon-board", chess, 6500, 35,
                "لوح طاولة ريزن كامل بالقطع والزهر، بعروق ذهب.",
                "اللوح بيتصب كقطعة واحدة، والمثلثات بتتعمل بألوان الريزن نفسها مش دهان، فمش بتتقشر مع الوقت. النقاط الذهبية ورق معدن حقيقي تحت الطبقة الأخيرة، والزهر بيتبعت مع الطقم. المقاس المفتوح 60×60 سم، وممكن يتعمل 50×50 للاستخدام اليومي.",
                "ريزن إيبوكسي، ورق ذهب، قطع خشب، زهر، صندوق تخزين.",
                new[] { ("50×50 سم", 6500m), ("60×60 سم", 8200m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("زمردي", "#1FBF8A"), ("رخام أبيض", "#EDE7DC") },
                new[] { "tawla-classic.jpg", "tawla-classic-2.jpg" }, featured: true, allowPhoto: false, madeToOrder: true, leadDays: 21),

            P("طاولة سفر صغيرة 45×45", "backgammon-travel", chess, 4200, 36,
                "طاولة صغيرة تتقفل وتتاخد معاك، ريزن وخشب.",
                "نفس فكرة الطاولة الكبيرة بس بمقاس السفر: بتتقفل على القطع والزهر جوه، ووزنها خفيف. الريزن بيتصب على لوح خشب رقيق عشان الوزن يفضل معقول، والطبقة الخارجية بتحمي من الخدوش.",
                "خشب زان، ريزن إيبوكسي، قطع خشب صغيرة، قفل مغناطيسي.",
                new[] { ("45×45 سم", 4200m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("أسود مطفي", "#22201D") },
                new[] { "tawla-travel.jpg", "tawla-travel-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 14),

            P("لعبة الداما (شيكرز)", "checkers-set", chess, 3200, 37,
                "لوح داما خشب وريزن بقطع فاتحة وغامقة.",
                "لوح بسيط وواضح، بيتصب بطبقة ريزن شفافة فوق مربعات الخشب، والقطع بتتشطب يدويًا عشان تتحرك بسلاسة. مناسب للعبة العيلة وللديكور على الترابيزة.",
                "خشب زان، ريزن إيبوكسي شفاف، قطع خشب.",
                new[] { ("40×40 سم", 3200m), ("50×50 سم", 4200m) },
                new[] { ("خشب طبيعي", "#B98B5E"), ("أسود مطفي", "#22201D") },
                new[] { "checkers-wood.jpg", "checkers-wood-2.jpg" }, allowPhoto: false, madeToOrder: true, leadDays: 12),

            P("طقم ديمينو ريزن", "dominoes-set", chess, 1450, 38,
                "٢٨ قطعة ديمينو ريزن في علبة خشب، بنقاط ذهب.",
                "كل قطعة بتتصب لوحدها، والنقاط بتتحفر وتتحط فيها رقائق ذهب. بتتبعت في علبة خشب مبطنة، وبتنفع كهدية صغيرة محترمة.",
                "ريزن إيبوكسي، رقائق ذهب، علبة خشب.",
                new[] { ("٢٨ قطعة", 1450m), ("طقم هدايا (علبة + كارت)", 1750m) },
                new[] { ("ذهبي", "#C8963E"), ("أزرق ملكي", "#0B3954"), ("رخام أبيض", "#EDE7DC") },
                new[] { "dominoes-wood.jpg", "dominoes-wood-2.jpg" }, allowPhoto: false, madeToOrder: false, leadDays: 7),

            P("طقم زهر (دادو) ريزن", "dice-set", chess, 650, 39,
                "طقم زهر ريزن بأرقام ذهبية، في كيس مخمل.",
                "طقم من خمس قطع زهر بأحجام مختلفة، الأرقام محفورة ومطلية ذهبي. بيتبعت في كيس مخمل صغير، وبيتنفع كهدية تذكارية في الأفراح.",
                "ريزن إيبوكسي، طلاء ذهبي، كيس مخمل.",
                new[] { ("٥ قطع", 650m), ("طقم هدايا (١٠ قطع)", 1150m) },
                new[] { ("ذهبي", "#C8963E"), ("فيروزي", "#087E8B"), ("وردي باستيل", "#F3C6D3") },
                new[] { "dice-set.jpg", "dice-set-2.jpg" }, allowPhoto: false, madeToOrder: false, leadDays: 5),

            P("علبة كوتشينة ريزن", "card-box", chess, 1100, 40,
                "علبة كوتشينة بإطار ريزن، بتحفظ الطقم من الرطوبة.",
                "العلبة بتتصب على قالب مخصص وبتتقفل بمغناطيس، وجواها مكان للطقم. سطحها بيتدهن بطبقة نهائية لامعة، وبتنفع هدية مع طقم كوتشينة محترم.",
                "ريزن إيبوكسي، قفل مغناطيسي، بطانة مخمل.",
                new[] { ("علبة واحدة", 1100m), ("علبة + طقم كوتشينة", 1350m) },
                new[] { ("أزرق ملكي", "#0B3954"), ("ذهبي", "#C8963E") },
                new[] { "card-box.jpg", "card-box-2.jpg" }, allowPhoto: false, madeToOrder: false, leadDays: 7)
        };

        // النصوص الإنجليزية للمنتجات الأصلية (المنتجات الجديدة بتكتب بالعربي والإنجليزي من الأول)
        var englishContent = new Dictionary<string, (string Name, string Short, string Desc)>
        {
            ["lawhat-almad-wal-jazr"] = ("Tide painting", "A sea painting with a white wave and turquoise depth, glossy like real water.",
                "Poured in three layers, each left a full day to cure before the next. The wave in the middle is made with a heat gun on wet resin, so it reads as movement rather than brushwork. The small size suits a narrow wall or an entryway; the large one becomes the focus of a room."),
            ["lawhat-almawja-al-aamiqa"] = ("Deep wave painting", "A dark blue painting with one strong wave, for calm walls.",
                "The blues are blended in stages and the wave rises from the bottom edge. The piece changes with the light: warm lamplight softens it, daylight deepens it."),
            ["lawhat-alshati-alhadi"] = ("Quiet shore painting", "Light surf and foam along the edge, like an early morning beach.",
                "A layer of real washed sand sits under the shoreline, then clear resin, then foam. It works well in a bedroom or dining room and gives a coastal feel without any other styling."),
            ["lawhat-alfayruz"] = ("Turquoise painting", "Pale turquoise with white veins, the lightest piece in the collection.",
                "The white veins are pulled by hand before the resin sets, so no two are alike. Keep it off direct sun if you want the colour to stay exactly as it is."),
            ["lawhat-alazraq-almalki"] = ("Royal blue painting", "Deep royal blue with fine gold veins.",
                "The gold is real metal leaf laid on the surface and sealed under the final resin layer. It suits a dark wall or an office, and reads expensive without shouting."),
            ["saaat-algeode-almazmorda"] = ("Emerald geode clock", "A wall clock shaped like a geode slice, emerald green with gold veins.",
                "The disc is cast in a silicone mould, then flattened and polished in stages until the surface is glassy. The movement is completely silent and runs on one AA battery for about a year."),
            ["saaat-algeode-alzahabia"] = ("Gold geode clock", "A blue disc with gold veins and a cream centre, like a cut stone.",
                "Our most ordered piece. The gold veins are laid one by one by hand and the centre takes a touch of cream sand. Made to the size you need, battery included."),
            ["saaat-alamethyst"] = ("Amethyst clock", "A purple geode with crystals, for bolder walls.",
                "The purple comes from translucent pigment layered with a crystal centre. It draws the eye, so it works best alone on an empty wall."),
            ["saaat-alhait-alsamta"] = ("Quiet wall clock", "A simple clock with a gold touch that fits anywhere.",
                "Our calmest design: a pale disc with gold hands and printed numerals. It suits offices and rooms that already have a lot going on."),
            ["siniat-alrukhham-alzahabia"] = ("Gold marble tray", "A white marble tray with gold veins and metal handles.",
                "Made for serving and for the table. The surface handles normal heat and wipes clean with a damp cloth, but it is not for the microwave or the dishwasher. Handles in gold or silver."),
            ["siniat-almawja"] = ("Wave tray", "A tray with a blue wave, a piece of sea on the table.",
                "Poured with the same technique as the sea paintings but on a small flat surface, so the wave reads tighter. It brings the coast to any table."),
            ["siniat-alazhar"] = ("Floral tray", "A wood and resin tray with dried flowers sealed inside.",
                "The flowers are dried naturally for two weeks before casting so the colour holds. This one is more for display than daily use, since the petals leave a slight texture on the surface."),
            ["siniat-algeode-almstadeera"] = ("Round geode tray", "A blue and gold geode tray, cut-stone look.",
                "Our most gifted tray. Cast in a round mould and flattened by hand, with the handles fitted after the resin is fully cured so they hold firm."),
            ["tablo-alward-almujaffaf"] = ("Dried rose frame", "A clear resin frame with dried roses and room for a photo.",
                "Dried flowers and a small photo share the centre. The clear resin keeps the flowers away from damp and dust, so the colour stays for years."),
            ["tablo-alzikra"] = ("Memory frame", "A dried flower frame with a photo, for a moment you want to keep.",
                "The photo sits in the middle with flowers around it, and the name and date are engraved on the edge. Made for engagements, weddings and family dates."),
            ["tablo-alazhar-almuallaqa"] = ("Hanging flower set", "A set of three small hanging frames, one flower each.",
                "Sold as a set of three that tells one story. Each piece hangs from a cord or stand and you can arrange them any way you like."),
            ["tablo-alhub"] = ("Love frame", "A simple pressed-flower frame for a quick gift.",
                "The simplest piece in the frame collection and the fastest to make. Made for Valentine's and birthdays, shipped in a gift box."),
            ["qiladat-alazhar"] = ("Flower necklace", "A clear resin necklace with a flower inside, on a steel chain.",
                "The flower is dried first, then cast. The pendant weighs under ten grams and the stainless chain does not tarnish."),
            ["midaliat-alward-alzahabia"] = ("Gold rose keyring", "A keyring with dried roses and gold flakes.",
                "Built from two layers: roses and gold flakes in the middle, clear resin on top. Ships in a small gift pouch and works as a wedding favour."),
            ["qiladat-alqamar"] = ("Crescent necklace", "A crescent pendant with a silver or gold shine.",
                "Cast in a crescent mould. The shine comes from a metallic powder layer under the resin, so it reads like polished metal."),
            ["midaliat-alward-aljaff"] = ("Amber rose keyring", "An amber keyring with dried roses, warm in the hand.",
                "The amber tone comes from the resin itself as it cures rather than from a dye, so every piece lands slightly different, and that is the point."),
            ["mujassam-alshati-fi-jawz-alhind"] = ("Beach in a coconut shell", "A real coconut shell holding a whole beach scene.",
                "A real shell is cleaned and dried, then poured in layers: sand, clear surf and green algae. It sits on a wooden base and every shell has its own shape."),
            ["mujassam-aljawza-alfayruzia"] = ("Turquoise coconut piece", "A turquoise shell with one wave, a piece of sea in your hand.",
                "One strong wave under a thick clear layer. It suits a desk or a bookshelf and gives a coastal feel without taking space."),
            ["mujassam-altahalub-alkhadra"] = ("Green algae coconut piece", "A shell with green algae and small shells, closest to nature.",
                "The most natural of the three: preserved algae, tiny shells and sand. Made for anyone who prefers natural texture over strong colour."),
            ["chess-set-40"] = ("Resin chess set, 40x40 board", "A resin chess board with gold veins and an engraved name, board only or with pieces.",
                "The board is cast in a square mould with a thick clear layer, then flattened over four passes until the pieces glide across it. Real metal leaf gives the gold veins and the name is engraved on the edge. Sold as a board alone or as a full set with a storage box."),
            ["chess-set-50"] = ("Grand chess set, 50x50", "A larger 50x50 board with amber pieces and silver veins.",
                "The bigger board plays more comfortably and suits a sitting room table. Pieces arrive in a lined wooden box and the board can sit on an optional leather stand. Allow about three weeks: the layers are thick and each one cures on its own."),
            ["chess-board-wood"] = ("Wood and resin chess board", "Natural wood and clear resin, and it hangs on the wall too.",
                "This one marries woodwork and resin: natural wood squares against clear resin squares, with a hand-finished edge. Add a hanging ring on the back and it goes on the wall when it is not in play."),
            ["river-table-100"] = ("River table 100x50", "Solid wood with turquoise resin between the split, a coffee table for the living room.",
                "A solid slab is split lengthwise and the gap poured in the colour you choose. After curing it is sanded in stages and sealed against water and normal heat. Legs in metal or wood, removable for shipping. Made to order in four to six weeks."),
            ["side-table-45"] = ("Side table 45x45", "A small wood and resin side table for beside a sofa or bed.",
                "The same river technique on a small surface, light enough to move around, with legs that bolt off. About three weeks to make."),
            ["coffee-table-110"] = ("Coffee table 110x60", "A large river coffee table for a wide living room.",
                "This size takes a whole seating area and the resin runs through the middle like a river. The top is sealed against water, so everyday cups and plates are fine without extra protection."),
            ["mirror-round"] = ("Round resin mirror", "A round mirror in a resin frame with gold veins and a warm light.",
                "The frame is poured in a round mould around the mirror itself, so there is no seam or lip. The warm LED strip sits at the back and runs on a battery or mains, whichever you choose. Standard size 60 cm, any size on request."),
            ["mirror-infinity"] = ("Infinity mirror", "A mirror piece with endless depth and light, like a tunnel of glow.",
                "Two mirrors facing each other with a layer of clear resin between them, and light at the edge repeating into the piece. Runs on mains or a rechargeable battery, with a touch switch. It draws attention, so it is best alone on a clear wall."),
            ["mirror-arch"] = ("Arched wall mirror", "An arched mirror in a resin frame for an entryway or bathroom.",
                "The arch is made in a custom mould and the frame is poured thick enough to take the weight. It hangs on hidden fixings and suits a hallway or above a dressing table."),
            ["lit-wall-piece"] = ("Lit wall piece", "A resin wall piece with warm light hidden in the frame.",
                "A resin panel in a deep frame with a concealed strip at the back that washes warm light onto the wall. Runs about 30 hours on a battery or on mains. Made for entries and corridors without a socket."),
            ["backgammon-board"] = ("Resin backgammon set", "A full backgammon board with pieces and dice, gold veined.",
                "The board is poured as one piece and the triangles are resin colour rather than paint, so they cannot peel. The gold points are real metal leaf under the final layer and the dice come with the set. Opens to 60x60 cm, or 50x50 for everyday play."),
            ["backgammon-travel"] = ("Travel backgammon 45x45", "A small set that folds up and travels, resin over wood.",
                "The same idea at travel size: it closes over the pieces and dice and stays light. The resin is poured over a thin wood core to keep the weight down, with a top layer against scratches."),
            ["checkers-set"] = ("Checkers set", "A wood and resin checkers board with light and dark pieces.",
                "A simple, legible board: clear resin over wood squares and hand-finished pieces that slide cleanly. Good for family games and for the coffee table."),
            ["dominoes-set"] = ("Resin dominoes", "28 resin dominoes in a wooden box, with gold pips.",
                "Each tile is cast on its own, the pips are recessed and filled with gold flake. It ships in a lined wooden box and makes a proper small gift."),
            ["dice-set"] = ("Resin dice set", "A set of resin dice with gold numbers, in a velvet pouch.",
                "Five dice in different sizes with engraved, gold-painted numbers. It comes in a small velvet pouch and works as a wedding favour."),
            ["card-box"] = ("Resin card box", "A resin card box that keeps a deck dry.",
                "Cast in a custom mould with a magnetic close and a space for the deck. The surface is sealed glossy and it pairs well with a decent pack of cards.")
        };
        foreach (var product in products)
        {
            if (englishContent.TryGetValue(product.Slug, out var text))
            {
                product.NameEn = text.Name;
                product.ShortDescriptionEn = text.Short;
                product.DescriptionEn = text.Desc;
            }
            product.CareNoteEn ??= "Wipe with a soft damp cloth. No microwave, no dishwasher, and keep it out of long direct sun.";
        }

        // مقاسات وألوان بالإنجليزي لكل المنتجات: الأرقام بتتحول لاتيني و"سم" تبقى cm، والألوان من قاموس ثابت
        var colourEnglish = new Dictionary<string, string>
        {
            ["أزرق ملكي"] = "Royal blue", ["فيروزي"] = "Turquoise", ["أخضر بحري"] = "Sea green",
            ["أزرق ليلي"] = "Midnight blue", ["رملي"] = "Sand", ["أبيض لؤلؤي"] = "Pearl white",
            ["زمردي"] = "Emerald", ["كريمي"] = "Cream", ["بنفسجي"] = "Violet", ["عاجي"] = "Ivory",
            ["ذهبي"] = "Gold", ["أسود مطفي"] = "Matte black", ["رخام أبيض"] = "White marble",
            ["وردي باستيل"] = "Pastel pink", ["أحمر خفيف"] = "Soft red", ["فضي"] = "Silver",
            ["عنبر"] = "Amber", ["شاطئ فيروزي"] = "Turquoise shore", ["غروب"] = "Sunset",
            ["أخضر طبيعي"] = "Natural green", ["خشب طبيعي"] = "Natural wood", ["شفاف"] = "Clear",
            ["دافي"] = "Warm", ["أزرق بارد"] = "Cool blue"
        };

        static string Latinise(string value)
        {
            var digits = new[] { '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩' };
            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                var index = Array.IndexOf(digits, chars[i]);
                if (index >= 0) chars[i] = (char)('0' + index);
            }
            return new string(chars).Replace("سم", "cm").Trim();
        }

        foreach (var product in products)
        {
            foreach (var size in product.Sizes)
                if (string.IsNullOrWhiteSpace(size.LabelEn)) size.LabelEn = Latinise(size.Label);

            foreach (var colour in product.ColorOptions)
                if (string.IsNullOrWhiteSpace(colour.NameEn) && colourEnglish.TryGetValue(colour.Name, out var englishColour))
                    colour.NameEn = englishColour;
        }

        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        db.HeroSlides.AddRange(
            new HeroSlide { Eyebrow = "فن الريزن اليدوي", Title = "البحر اللي مش بيتحرك", Subtitle = "لوحات وقطع ريزن بتتصب طبقة طبقة، وكل قطعة بتطلع لوحدها. بتشوف فيها حاجة جديدة كل مرة.", ImageUrl = "/images/site/hero-1.jpg", CtaText = "اتفرج على المجموعة", CtaUrl = "/shop", SortOrder = 1 },
            new HeroSlide { Eyebrow = "قطع واحدة بس", Title = "لمعة الرمل في إيدك", Subtitle = "ساعات جيود وصواني رخام بعروق ذهب حقيقي، مصنوعة يدويًا في القاهرة.", ImageUrl = "/images/site/hero-2.jpg", CtaText = "صمّم قطعتك", CtaUrl = "/shop", SortOrder = 2 },
            new HeroSlide { Eyebrow = "هدايا بمعنى", Title = "صورة وورد واسم محفور", Subtitle = "تابلوهات مناسبات بتحفظ اللحظة، وبتوصل جاهزة في علبة هدية.", ImageUrl = "/images/site/hero-3.jpg", CtaText = "تابلوهات المناسبات", CtaUrl = "/shop?category=occasion-frames", SortOrder = 3 },
            new HeroSlide { Eyebrow = "من الورشة", Title = "كل قطعة بتاخد وقتها", Subtitle = "الصب، التجفيف، التشطيب، والتلميع. من 7 لـ 14 يوم عشان تطلع بالشكل اللي يستاهل.", ImageUrl = "/images/site/hero-4.jpg", CtaText = "شوف طريقة التصنيع", CtaUrl = "/#process", SortOrder = 4 });

        db.ProcessSteps.AddRange(
            new ProcessStep { Title = "اختيار القطعة والمقاس", Description = "بتختار القطعة والمقاس واللون، ولو تابلو مناسبات بتضيف الصورة والاسم.", IconKey = "pick", SortOrder = 1 },
            new ProcessStep { Title = "تأكيد العربون", Description = "بتبعت الطلب على واتساب وبتدفع عربون 50% عشان نبدأ. الباقي عند التسليم.", IconKey = "deposit", SortOrder = 2 },
            new ProcessStep { Title = "الصب على طبقات", Description = "الريزن بيتصب على طبقات، وكل طبقة بتستنى 24 ساعة تجف قبل اللي بعدها.", IconKey = "pour", SortOrder = 3 },
            new ProcessStep { Title = "إضافة الورد والكريستال", Description = "الورد المجفف ورقائق الذهب والكريستال بيتحطوا باليد في الطبقة الوسطى.", IconKey = "detail", SortOrder = 4 },
            new ProcessStep { Title = "التشطيب والتلميع", Description = "بعد آخر طبقة، القطعة بتتشطب بأحجار مختلفة لحد ما السطح يبقى زجاجي.", IconKey = "polish", SortOrder = 5 });

        db.FaqItems.AddRange(
            new FaqItem { Question = "القطعة بتاخد قد إيه؟", Answer = "القطع الصغيرة زي الإكسسوارات بتاخد من 5 لـ 7 أيام. اللوحات والتابلوهات من 10 لـ 14 يوم، حسب عدد الطبقات. بنبعتلك موعد التسليم على واتساب أول ما الطلب يتأكد.", SortOrder = 1 },
            new FaqItem { Question = "بدفع إزاي؟", Answer = "عربون 50% عند تأكيد الطلب، والباقي عند التسليم. التحويل بيتم على فودافون كاش أو انستاباي، والتفاصيل بتتبعت على واتساب مع تأكيد الطلب.", SortOrder = 2 },
            new FaqItem { Question = "الشحن بيوصل لكل المحافظات؟", Answer = "أيوه، بنشحن لكل محافظات مصر. الشحن مجاني للطلبات فوق 3000 جنيه، وغير كده بيضاف حسب المحافظة. القطع القابلة للكسر بتتغلف بطبقتين فوم وصندوق خشب.", SortOrder = 3 },
            new FaqItem { Question = "الريزن بيصفر أو بيتغير لونه؟", Answer = "الريزن اللي بنستخدمه مقاوم للأشعة فوق البنفسجية، بس زي أي مادة، الأفضل متحطش القطعة في شمس مباشرة لساعات طويلة. في الأوض العادية اللون بيفضل ثابت لسنين.", SortOrder = 4 },
            new FaqItem { Question = "ينفع أغيّر التصميم بعد الطلب؟", Answer = "لو لسه في أول 24 ساعة من تأكيد الطلب، أيوه. بعد ما الصب يبدأ، التغيير صعب لأن الطبقات بتتمسك ببعض. كلمنا على واتساب وهنشوف نقدر نعمل إيه.", SortOrder = 5 },
            new FaqItem { Question = "بتعملوا قطع بطلب خاص؟", Answer = "أيوه، ودي أكتر حاجة بنحبها. ابعتلنا المقاس والفكرة واللون على واتساب، وهنبعتلك عرض سعر وتصميم مبدئي قبل ما نبدأ.", SortOrder = 6 });

        db.Testimonials.AddRange(
            new Testimonial { Name = "منة ع.", City = "القاهرة", Rating = 5, Body = "طلبت لوحة البحر 60×40، ووصلت أحلى من الصور. اللون بيختلف حسب النور وده اللي خلاها مميزة.", ProductName = "لوحة المد والجزر" },
            new Testimonial { Name = "كريم ح.", City = "الجيزة", Rating = 5, Body = "الساعة وصلت متغلفة بشكل محترم جدًا، والماكينة فعلًا صامتة. اتعاملت معاهم تاني بعديها.", ProductName = "ساعة الجيود الذهبية" },
            new Testimonial { Name = "سارة م.", City = "الإسكندرية", Rating = 5, Body = "طلبت تابلو لخطوبتي بصورة واسم وتاريخ. الورد كان طبيعي والخط واضح، وكل الناس سألت عليه.", ProductName = "تابلو الذكرى" },
            new Testimonial { Name = "أحمد ف.", City = "المنصورة", Rating = 4, Body = "الصينية جميلة جدًا والتشطيب نضيف. استنيت شوية أطول من المتوقع بس النتيجة تستاهل.", ProductName = "صينية الرخام الذهبي" });

        await db.SaveChangesAsync();

        // طلبات تجريبية عشان لوحة التحكم تبقى فيها بيانات من أول يوم
        var demoOrders = new List<Order>
        {
            new() { OrderNumber = "RA-261210-001", CustomerName = "عميل تجريبي ١", Phone = "01000000001", City = "القاهرة", Address = "مدينة نصر", Status = OrderStatus.Delivered, CreatedAt = DateTime.UtcNow.AddDays(-4), Subtotal = 3200, ShippingFee = 0, Total = 3200, DepositPercent = 50, DepositAmount = 1600,
                Items = new List<OrderItem> { new() { ProductId = products[0].Id, ProductName = products[0].Name, SizeLabel = "60×40 سم", ColorName = "أزرق ملكي", UnitPrice = 3200, Quantity = 1 } } },
            new() { OrderNumber = "RA-261211-002", CustomerName = "عميل تجريبي ٢", Phone = "01000000002", City = "الجيزة", Status = OrderStatus.InProduction, CreatedAt = DateTime.UtcNow.AddDays(-2), Subtotal = 3400, ShippingFee = 60, Total = 3460, DepositPercent = 50, DepositAmount = 1730,
                Items = new List<OrderItem> { new() { ProductId = products[6].Id, ProductName = products[6].Name, SizeLabel = "قطر 45 سم", ColorName = "أزرق ملكي", UnitPrice = 3400, Quantity = 1 } } },
            new() { OrderNumber = "RA-261213-003", CustomerName = "عميل تجريبي ٣", Phone = "01000000003", City = "الإسكندرية", Status = OrderStatus.Pending, CreatedAt = DateTime.UtcNow.AddDays(-1), Subtotal = 2000, ShippingFee = 60, Total = 2060, DepositPercent = 50, DepositAmount = 1030,
                Items = new List<OrderItem>
                {
                    new() { ProductId = products[13].Id, ProductName = products[13].Name, SizeLabel = "قطر 25 سم", ColorName = "وردي باستيل", EngravingText = "٣٠ سبتمبر", PhotoAddOn = true, PhotoAddOnPrice = 45, UnitPrice = 1195, Quantity = 1 },
                    new() { ProductId = products[18].Id, ProductName = products[18].Name, SizeLabel = "قطعة فردية", ColorName = "ذهبي", UnitPrice = 350, Quantity = 1 }
                } }
        };
        db.Orders.AddRange(demoOrders);
        await db.SaveChangesAsync();
    }

    private static async Task SeedSettingsAsync(ApplicationDbContext db)
    {
        var defaults = new List<SiteSetting>
        {
            S(SiteSetting.Keys.BrandName, "لمعة رمل", "brand", "اسم البراند بالعربي", "text", 1),
            S(SiteSetting.Keys.BrandLatinName, "Lam3et Raml", "brand", "اسم البراند باللاتيني", "text", 2),
            S(SiteSetting.Keys.BrandLogoText, "لمعة رمل", "brand", "نص الشعار في الهيدر", "text", 3),
            S(SiteSetting.Keys.BrandTagline, "فن الريزن اليدوي", "brand", "الشعار النصي (tagline)", "text", 4),
            S(SiteSetting.Keys.BrandAbout, "استوديو صغير في القاهرة بيحوّل الريزن لقطع فنية: لوحات بحر، ساعات جيود، صواني، وتابلوهات مناسبات. كل قطعة بتتصب باليد وبتاخد وقتها.", "brand", "نبذة عن الاستوديو", "textarea", 5),

            S(SiteSetting.Keys.ContactPhone, "01000000000", "contact", "رقم التليفون", "text", 10),
            S(SiteSetting.Keys.WhatsAppNumber, "201000000000", "contact", "رقم واتساب (بصيغة دولية بدون +)", "text", 11),
            S(SiteSetting.Keys.ContactEmail, "hello@lam3etraml.com", "contact", "الإيميل", "text", 12),
            S(SiteSetting.Keys.ContactAddress, "القاهرة، مصر", "contact", "العنوان", "text", 13),
            S(SiteSetting.Keys.WorkingHours, "من السبت للخميس، 11 ص لـ 8 م", "contact", "مواعيد العمل", "text", 14),

            S(SiteSetting.Keys.SocialInstagram, "https://instagram.com/", "social", "رابط إنستجرام", "url", 20),
            S(SiteSetting.Keys.SocialFacebook, "https://facebook.com/", "social", "رابط فيسبوك", "url", 21),
            S(SiteSetting.Keys.SocialTiktok, "", "social", "رابط تيك توك", "url", 22),

            S(SiteSetting.Keys.DepositPercent, "50", "order", "نسبة العربون %", "number", 30),
            S(SiteSetting.Keys.ShippingFee, "60", "order", "سعر الشحن (ج.م)", "number", 31),
            S(SiteSetting.Keys.FreeShippingOver, "3000", "order", "شحن مجاني فوق (ج.م)", "number", 32),
            S(SiteSetting.Keys.Currency, "ج.م", "order", "العملة", "text", 33),

            S(SiteSetting.Keys.DefaultTheme, "ocean", "design", "الثيم الافتراضي (ocean / geode / floral)", "text", 40),
            S(SiteSetting.Keys.AnnouncementEnabled, "true", "design", "تشغيل الشريط الإعلاني", "bool", 41),
            S(SiteSetting.Keys.Announcement, "شحن مجاني للطلبات فوق 3000 ج.م — القطع بتتصب بالطلب وتاخد من 7 لـ 14 يوم", "design", "نص الشريط الإعلاني", "text", 42)
        };

        var existing = await db.SiteSettings.Select(s => s.Key).ToListAsync();
        foreach (var setting in defaults.Where(d => !existing.Contains(d.Key)))
            db.SiteSettings.Add(setting);

        await db.SaveChangesAsync();
    }

    private static SiteSetting S(string key, string value, string group, string label, string inputType, int sort) =>
        new() { Key = key, Value = value, Group = group, Label = label, InputType = inputType, SortOrder = sort };

    private static Product P(string name, string slug, Category category, decimal basePrice, int sort,
        string shortDescription, string description, string materials, (string Label, decimal Price)[] sizes,
        (string Name, string Hex)[] colors, string[] images, bool featured = false, bool allowPhoto = false,
        bool allowEngraving = true, bool madeToOrder = false, int leadDays = 10)
    {
        var product = new Product
        {
            Name = name,
            Slug = slug,
            CategoryId = category.Id,
            Category = category,
            BasePrice = basePrice,
            SortOrder = sort,
            ShortDescription = shortDescription,
            Description = description,
            Materials = materials,
            IsFeatured = featured,
            IsPublished = true,
            IsMadeToOrder = madeToOrder,
            LeadTimeDays = leadDays,
            AllowColorChoice = true,
            AllowEngraving = allowEngraving,
            AllowPhotoAddOn = allowPhoto,
            PhotoAddOnPrice = allowPhoto ? 45m : 0m,
            EngravingHint = allowEngraving ? "اكتب الاسم أو التاريخ اللي تحبه، والخط هيكون بسيط وواضح." : null,
            CareNote = "امسحها بقطعة قماش ناعمة مبلولة. ممنوع الميكروويف وغسالة الأطباق، ويفضل متحطهاش في شمس مباشرة."
        };
        var i = 0;
        foreach (var (label, price) in sizes)
            product.Sizes.Add(new ProductSize { Label = label, Price = price, SortOrder = i++, IsDefault = i == 1 });
        i = 0;
        foreach (var (colorName, hex) in colors)
            product.ColorOptions.Add(new ProductColorOption { Name = colorName, Hex = hex, SortOrder = i++ });
        i = 0;
        foreach (var image in images)
            product.Images.Add(new ProductImage { Url = $"/images/products/{image}", AltText = name, SortOrder = i++ });
        return product;
    }
}
