// Build-specific performance changes. Only replacement bytes are stored.
// Positions are decimal file offsets. All unchanged bytes come from the local Steam file.
internal static class Data {
    internal const string Original = "d4584fdaf6593ca08696715c8fb773a87bde28727c92b6b7f796c9b01aab16fe";
    internal const string Result = "a2a7e02c95461004b97bd0b93a306350eab04dbc6ed17354223d9402bfcdd161";
    internal const int Length = 56600184;
    internal const int ResultLength = 56602112;
    internal static void Apply(byte[] data) {
        // Header count
        Set(data, 334, "07");
        // Uninitialized memory
        Set(data, 366, "80");
        // Image size
        Set(data, 410, "0b04");
        // Zero-filled, non-executable lookup hints
        Set(data, 832, "2e6c63696478");
        Set(data, 842, "80");
        Set(data, 845, "508b03");
        Set(data, 868, "80");
        Set(data, 871, "c0");
        // Check four IDs per iteration when removing entries
        Set(data, 13997526, "8f");
        Set(data, 13997531, "8b97d400");
        Set(data, 13997537, "31c0c4e1f96ec3c4e27d59c0");
        Set(data, 13997550, "8d40044139d07712c4e27d290cc1c4e27d17c975054489c0ebe539d0731648391cc17404ffc0ebd7ffca4c8b04d14c89");
        Set(data, 13997598, "04c1ebcbc5f877");
        // Start a fresh fleet scan for this update
        Set(data, 15834685, "4d");
        Set(data, 15834687, "64");
        Set(data, 15834690, "4d39e50f84b9000000488d1daea5990231f64d8b75");
        Set(data, 15834712, "4c89f24c89f9418b473489442420e875f6ffff84c075244c89f1e8c984ebff31f6");
        Set(data, 15834746, "7a9090");
        // Reuse completed adjacent visits only with a stable queue
        Set(data, 15834780, "da4c39f674534c89f1e8d6fcebff488b388b700c85f67ec3488b178b420c25ffff1f");
        Set(data, 15834815, "8b0483413b47347d0e498b4f28488b0cc148394a08740b4d89f04c89f9e8ef9300004883c708ffce75cb8b442420413b");
        Set(data, 15834863, "4734490f44f64983c5084d39e50f8552ffff");
        Set(data, 15834882, "9090");
        // Verify ship references and remember current positions
        Set(data, 15872783, "48");
        Set(data, 15872785, "4d2848");
        Set(data, 15872789, "134c8d0de3109902ffc8448b44c1");
        Set(data, 15872804, "4181e0ffff1f0043890481");
        Set(data, 15872816, "3914c1740685c075e4eb10e9eb0000009090909090909090909090");
        // Check four IDs per iteration on membership tests
        Set(data, 16184960, "8bd98b4b2c85c97e33");
        Set(data, 16184971, "4320c4e27d5944243883e9047c12c4e27d290cc8c4e27d17c974eec5f877eb3ec5f87783c1047409483954c8f8742fe2");
        Set(data, 16185019, "f7");
        Set(data, 16185022, "ca48");
        Set(data, 16185025, "d3");
        // Numbered names. Three initial branches call the lookup before formatting.
        // The original comparison verifies the chosen name and handles retries.
        // Section metadata, Windows unwind entry, and per-call bit set routine.
        Set(data, 11832137, "a6010000");
        Set(data, 11832147, "9c010000");
        Set(data, 11832157, "92010000");
        Set(data, 11832563, "e808b7560389c3894424349090");
        Set(data, 334, "0800");
        Set(data, 408, "00600b04");
        Set(data, 356, "00e67802");
        Set(data, 872, "2e6c636e616d65734001000000500b040002000000a85f0300000000000000000000000020000060");
        Set(data, 56600576, "488d542448488b8d300200004189d890565741544881ec000c0000458bc0418bc085c00f8ef90000004c6361");
        Set(data, 56600620, "0c4983fc100f8ceb0000004c03e04981fcffffff7f0f87db0000004c2be049c1e4054c8b094d03e14c898c24");
        Set(data, 56600664, "200c00004c8b5a104c8bd248837a180f76034c8b12488bfc33c0b980010000f348ab4c8b8c24200c0000498b");
        Set(data, 56600708, "5110492bd34883ea024883fa097756498bf9498379180f7603498b3942803c1f20754242807c1f0130743a49");
        Set(data, 56600752, "8bf2498bcb4885c9f3a6752d33c00fb64f0183e93083f909771f486bc00a4803c148ffc748ffca79e5492bc0");
        Set(data, 56600796, "483d006000007305480fab04244983c1204d3bcc729033c9488b04cc48f7d04885c07516ffc181f980010000");
        Set(data, 56600840, "72ea4181c000600000e957ffffff480fbcc0c1e10603c14103c04881c4000c0000415c5f5ec30000010b0500");
        Set(data, 56600884, "0b01800104c0027001600000");
        Set(data, 720, "8cd21900");
        Set(data, 492, "8cd21900");
        Set(data, 56133760, "10500b042e510b0430510b04");
        // Check both ID fields before resolving a combat entry. Validate the resolved ID and retain list order.
        Set(data, 30425956, "31db4889d54889ce395e147e2f4885d2742a488b7d08488b4608488b0cd8483979087510e883fc9bff4885c0");
        Set(data, 30426000, "740648397808741fffc33b5e147cdb90");
        // Search sorted modifier keys two steps per loop. Keep the original modifier evaluation.
        Set(data, 5921983, "488bda4c63490c33ff488b314585c97e47498bc148c1e004443b4406f07739418bc1d1e8742d442bc848c1e0");
        Set(data, 5922027, "044803c6443940f0480f42f0418bc1d1e87414442bc848c1e0044803c6443940f0480f42f0ebcc4439067407");
        Set(data, 5922071, "e9890000009090");
        // Extend the existing code section within its reserved file alignment.
        Set(data, 880, "b7010000");
        // Scan 16 list entries per full block and apply the original swap removal in order.
        Set(data, 56600896, "33c0c4c1f96ec0c4e27d59c0448d4810443bca7742c4e27d290cc1c4e27d2954c120c4e27d295cc140c4e27d");
        Set(data, 56600940, "2964c160c5f5ebcac5e5ebdcc5f5ebcbc4e27d17c97505418bc1ebc4c57dd7d1450fbcd241c1ea034103c23b");
        Set(data, 56600984, "c273164c3904c17404ffc0eba7ffca4c8b14d14c8914c1eb9b8bc2c5f877c3");
        // Call the removal routine and resume at the existing index repair.
        Set(data, 13997537, "4989d8e857af350389c2eb38");
        // AVX2 membership checks for front lists and ordered province pairs.
        Set(data, 357, "e8");
        Set(data, 880, "8602");
        Set(data, 889, "04");
        Set(data, 16217392, "e882d0130385c00f8547ff");
        Set(data, 16217404, "ff9090909090");
        Set(data, 16222664, "4489d9e844bc130385c00f850601");
        Set(data, 16222679, "0090909090909090909090");
        Set(data, 16222736, "89d1e8fdbb130385c0");
        Set(data, 16222746, "85");
        Set(data, 16222751, "90909090909090909090");
        Set(data, 56601015, "33c04883fd087237c4e1f96ec3c4e27d59c0488d4df8c4c27d290cc6c4c27d2954c620c5f5ebcac4e27d17c9");
        Set(data, 56601059, "75224883c008483bc176dfc5f877483bc5740e49391cc6740e48ffc0483bc572f233c0c3c5f877b801");
        Set(data, 56601103, "c3cccccccc83f904724ec4e1f96ec5c4e3f922c301c4e37d38c001c4e27d2908c4e27d295020c4e37d05d905");
        Set(data, 56601147, "c4e37d05e205c5f5dbcbc5eddbd4c5f5ebcac4e27d17c975294883c04083e90483f90473cac5f87785c97413");
        Set(data, 56601191, "483928750648395808740e4883c010ffc975ed33c0c3c5f877b801");
        Set(data, 56601221, "c3");
        // Batch state changes and refresh each affected country before the next state.
        // The new nested call has a corresponding x64 unwind entry.
        Set(data, 492, "98");
        Set(data, 720, "98");
        Set(data, 880, "f303");
        Set(data, 3197583, "e8e07cda03483bde743190909090909090");
        Set(data, 3197642, "e80c7dda03");
        Set(data, 3197648, "157dda03");
        Set(data, 7459474, "e8ef7399039090");
        Set(data, 7459731, "83739903");
        Set(data, 10664038, "e82f8e68037e26e88e565400e83b8e6803e8f4a44c0048ffc6483bf37ceee8918e6803e822ad540090909090");
        Set(data, 10664082, "90");
        Set(data, 15688415, "eae31b03");
        Set(data, 56133772, "1a530b0469530b046c530b04");
        Set(data, 56601222, "4c8b2cdf4533e44c89a424a801");
        Set(data, 56601237, "c3cccccccc48c78424a801");
        Set(data, 56601254, "48635f244885dbc3cccccccc488b4f18450fb6cd4533c0488d952802");
        Set(data, 56601284, "488b0cf1c3cccccccc4c8d159d8c66fc4c39555f740d4c8d159b7197fc4c39555f752a4c8d950702");
        Set(data, 56601326, "4d8b0a33c0493bc1730b49394cc2087411ffc0ebf083f810730949894cc20849ff02c3e96af369fccccccccc");
        Set(data, 56601370, "4883ec3848894c242033c0483b8424e001");
        Set(data, 56601389, "7319488b8cc4e801");
        Set(data, 56601399, "ffc089442428e83ef369fc8b442428ebdd4c8d15488c66fc4c39542438750e488b4c24204883c438e96c8897");
        Set(data, 56601443, "fc4883c438c3");
        Set(data, 56601452, "010401");
        Set(data, 56601456, "0462");
        Set(data, 56601460, "c6442430");
        Set(data, 56601465, "4c8d15e81c74fe4c39177554837f1401754e488b4708488b");
        Set(data, 56601490, "4c8d15af3a72fe4c391074314c8d15939498fe4c3910752f837814017529488b4008488b");
        Set(data, 56601527, "4c8d152ad173fe4c3910740c4c8d1526d373fe4c3910750ac644243001e927c7ebfcc3cc807c2430");
        Set(data, 56601568, "7405e9c91decfcc3cc488d4c2438e99d884cfc");
        // Consolidate annexation refreshes, combine equipment scans, read ahead,
        // simplify path comparisons and recheck completed jobs during backoff.
        Set(data, 357, "ea");
        Set(data, 880, "9504");
        Set(data, 889, "06");
        Set(data, 7459475, "d375");
        Set(data, 7459731, "ec74");
        Set(data, 13191114, "48ba000040");
        Set(data, 13191120, "2000000048859130060000752d448b496c4585c97e20488b416048837808007e0c488b08");
        Set(data, 13191157, "859110040000750d4883c01041ffc975e433c0eb02b00190909090909090");
        Set(data, 14515232, "e828cc2d0389c39090");
        Set(data, 15689456, "0ce11b03");
        Set(data, 19587376, "440fb7411d440fb74a1d");
        Set(data, 19587387, "8bc04133c1a9000100007541488b01483b0275444181e0a00000004181e1a00000004183f0204183f120453b");
        Set(data, 19587431, "c1751a488b4108483b420875238a411c3a421c7508668b4118663b42180f92c0c341c1e908418bc183e001c3");
        Set(data, 19587475, "0f9fc0");
        Set(data, 19587479, "0f9cc0c3909090909090909090909090909090909090909090909090909090909090909090");
        Set(data, 39195051, "89c8f390807b60027408ffc8");
        Set(data, 39195064, "f4");
        Set(data, 56601374, "e814010000");
        Set(data, 56601600, "4c8d156a8b66fc4c39555f740d4c8d15687097fc4c39555f75144883bd0702");
        Set(data, 56601634, "740a803d8d5e34ff");
        Set(data, 56601643, "7501c3e95d98cafccccccccc48894c24284883bc24e801");
        Set(data, 56601669, "7405e94498cafcc3488d4660493bc7730a488b");
        Set(data, 56601689, "0f188888");
        Set(data, 56601696, "488b068b8088");
        Set(data, 56601705, "c34c8b2cdf4533e44885db75084c89a424a801");
        Set(data, 56601726, "c3cccccccc8d43013b45ac7d05e9408797fce985feffff");
    }
    static void Set(byte[] target, int pos, string hex) {
        for (int i=0; i<hex.Length; i+=2)
            target[pos++] = System.Convert.ToByte(hex.Substring(i,2),16);
    }
    internal const string Defines = @"-- BetterHOI4Engine | Optional single-player AI and map scheduling

NDefines.NAI.AI_UPDATE_ROLES_FREQUENCY_HOURS = 89
NDefines.NAI.AIFC_UPDATE_FREQUENCY_DAYS = 9
NDefines.NAI.AIFC_PATH_MAX_COST = 5.0
NDefines.NAI.AIFC_UNIT_NUDGE_FREQUENCY_DAYS = 23
NDefines.NAI.HOURS_BETWEEN_ENCIRCLEMENT_DISCOVERY = 109
NDefines.NAI.UPDATE_SUPPLY_MOTORIZATION_FREQUENCY_HOURS = 83
NDefines.NAI.UPDATE_SUPPLY_BOTTLENECKS_FREQUENCY_HOURS = 229
NDefines.NAI.UPGRADE_DIVISION_RELUCTANCE = 13
NDefines.NAI.DAYS_BETWEEN_CHECK_BEST_TEMPLATE = 13
NDefines.NAI.DAYS_BETWEEN_CHECK_BEST_EQUIPMENT = 17
NDefines.NAI.RESEARCH_DAYS_BETWEEN_WEIGHT_UPDATE = 11
NDefines.NAI.EQUIPMENT_MARKET_UPDATE_FREQUENCY_DAYS = 19
NDefines.NAI.AI_NAVAL_GOALS_UPDATE_FREQUENCY_DAYS = 13
NDefines.NAI.AI_CONVOY_COUNT_CACHE_REBUILD_INTERVAL_HOURS = 43
NDefines.NAI.CONVOY_RAIDING_TARGET_RECALC_DAYS = 23
NDefines.NAI.AI_OBJECTIVE_DEFAULT_TARGET_RECALC_DAYS = 8
NDefines.NAI.DAYS_BETWEEN_AIR_PRIORITIES_UPDATE = 7
NDefines.NAI.RAIDS_CREATE_FREQUENCY_DAYS = 67
NDefines.NRaids.MAX_STATE_TARGETS_TO_EVALUATE_PER_HOUR = 20

NDefines_Graphics.NGraphics.MAPICON_GROUP_PASSES = 12
NDefines_Graphics.NGraphics.GRADIENT_BORDERS_REFRESH_FREQ = 0.20
NDefines.NRaids.MAX_TARGETS_TO_UPDATE_PER_FRAME = 40

NDefines.NNavy.AI_MAX_TASKFORCES_PER_TRAINING_OBJECTIVE = 2
NDefines.NAI.REPAIR_TASKFORCE_SIZE = 8
NDefines.NAI.MAX_AIR_REGIONS_TO_CARE_ABOUT = 4
NDefines.NAI.AI_AIR_MISSION_COVERAGE_TO_STAY_PUT = 0.43
NDefines.NAI.AIR_SCORE_DISTANCE_IMPACT = 0.4
";
    // Expected output of the local template generator, in ordinal filename order.
    internal static readonly string[] Templates = {
        "ba33ab7ea853c6fc23f4b0cb614f3f64b67ab36ea4b5ec42adb1b3b8008ae31a", // ENG_fleet_templates.txt
        "b308a2f9e537ec4a91237af8a0b5082e1d2dbb57b58ca159e159733d8d15ef6e", // ENG_taskforce_templates.txt
        "1a9359ed75f698f337fa3863b183075806b1c0a45a41c64e04a291b2a3515f3f", // FRA_fleet_templates.txt
        "c90a4963e31b9363bb34945d7945a89a083182e4841745521cfdf5e9cc1aa451", // FRA_taskforce_templates.txt
        "29f86b14cd68b89fdc97a808ef77d04163504735347f77d64c392e184e54baab", // GER_fleet_templates.txt
        "c45e5f65d109d9e61f82ca3455038867e280bc03bd632a5e5a490ba1a7ef49cd", // GER_taskforce_templates.txt
        "6050202b201e203510976a82aac2243d442d1f0df5e8fa9b08c1937c491c8155", // ITA_fleet_templates.txt
        "3c0d399918cdda2000989f8ea62048b6533b87889aab43d1d04e31c4d37c4aab", // ITA_taskforce_templates.txt
        "3cc8f8daa521ba0709a5ac13ef9cdcaf2610399c5c0d391075272e48182bba69", // JAP_fleet_templates.txt
        "d2f82c12b97457377a5c1f0fa696293c5acea004e0ef7172eeed253ee996751f", // JAP_taskforce_templates.txt
        "e98ebce9f0b4f7953860384b196c4288803e90251e40b4c8846617c59a86d647", // SOV_fleet_templates.txt
        "f768f789346fb163e26587cd9ab117aaf715cafdd75c52fd118df4a5c298b95b", // SOV_taskforce_templates.txt
        "cf9ca78cbb93ab18f9af2c5183be20e5d03b8fc3a194fd067327b477550c6f31", // USA_fleet_templates.txt
        "7d73375bd1ce8e98a8d635b79587f0ee4a27e9119936e7401608805b976f45dd", // USA_taskforce_templates.txt
        "3f2f43782cd496f78e8d93d7a5e1ed7184a4b1be9db230e90931d2ef3345ca47", // generic_fleet_templates.txt
        "10b079e2f32f8fd0f7fb4e7e51a8cefd842029c860f370d82f64115bc9b5932c", // generic_taskforce_templates.txt
    };
}
