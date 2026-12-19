#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void mj_module_init_noop()
    {
    }

    public static void mj_module_exit_noop()
    {
    }

    public static void mj_stub_noop_h()
    {
    }

    public static void mj_stub_noop_i()
    {
    }

    public static int chatter_line(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        if ((uint)a1 <= 9U)
        {
            switch (a1)
            {
                case 0:
                    goto L_EC124;
                case 1:
                    goto L_EC118;
                case 2:
                    v10 = a2 - 960;
                    if ((uint)v10 > 340U) goto L_EC124;
                    switch (v10)
                    {
                        case 0:
                            v2 = 0x256240;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x256260;
                            goto L_EC128;
                        case 20:
                            v2 = 0x256278;
                            goto L_EC128;
                        case 30:
                            v2 = 0x256298;
                            goto L_EC128;
                        case 40:
                            v2 = 0x2562B0;
                            goto L_EC128;
                        case 50:
                            v2 = 0x2562D0;
                            goto L_EC128;
                        case 60:
                            v2 = 0x2562F0;
                            goto L_EC128;
                        case 70:
                            v2 = 0x256310;
                            goto L_EC128;
                        case 80:
                            v2 = 0x256328;
                            goto L_EC128;
                        case 90:
                            v2 = 0x256340;
                            goto L_EC128;
                        case 100:
                            v2 = 0x256360;
                            goto L_EC128;
                        case 110:
                            v2 = 0x256380;
                            goto L_EC128;
                        case 120:
                            v2 = 0x2563A0;
                            goto L_EC128;
                        case 130:
                            v2 = 0x2563B0;
                            goto L_EC128;
                        case 140:
                            v2 = 0x2563C8;
                            goto L_EC128;
                        case 150:
                            v2 = 0x2563E0;
                            goto L_EC128;
                        case 160:
                            v2 = 0x2563F8;
                            goto L_EC128;
                        case 170:
                            v2 = 0x256408;
                            goto L_EC128;
                        case 180:
                            v2 = 0x256428;
                            goto L_EC128;
                        case 190:
                            v2 = 0x256440;
                            goto L_EC128;
                        case 200:
                            v2 = 0x256448;
                            goto L_EC128;
                        case 210:
                            v2 = 0x256458;
                            goto L_EC128;
                        case 220:
                            v2 = 0x256470;
                            goto L_EC128;
                        case 230:
                            v2 = 0x256480;
                            goto L_EC128;
                        case 240:
                            v2 = 0x256498;
                            goto L_EC128;
                        case 250:
                            v2 = 0x2564B8;
                            goto L_EC128;
                        case 260:
                            v2 = 0x2564D8;
                            goto L_EC128;
                        case 270:
                            v2 = 0x2564F0;
                            goto L_EC128;
                        case 280:
                            v2 = 0x256518;
                            goto L_EC128;
                        case 290:
                            v2 = 0x256528;
                            goto L_EC128;
                        case 300:
                            v2 = 0x256550;
                            goto L_EC128;
                        case 310:
                            v2 = 0x256580;
                            goto L_EC128;
                        case 320:
                            v2 = 0x2565A0;
                            goto L_EC128;
                        case 330:
                            v2 = 0x2565C0;
                            goto L_EC128;
                        case 340:
                            v2 = 0x256220;
                            goto L_EC128;
                    }
                    return 0;
                case 3:
                    v9 = a2 - 960;
                    if ((uint)v9 > 340U) goto L_EC124;
                    switch (v9)
                    {
                        case 0:
                            v2 = 0x2565F8;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x256608;
                            goto L_EC128;
                        case 20:
                            v2 = 0x256620;
                            goto L_EC128;
                        case 30:
                            v2 = 0x256640;
                            goto L_EC128;
                        case 40:
                            v2 = 0x256650;
                            goto L_EC128;
                        case 50:
                            v2 = 0x256660;
                            goto L_EC128;
                        case 60:
                            v2 = 0x256670;
                            goto L_EC128;
                        case 70:
                            v2 = 0x256688;
                            goto L_EC128;
                        case 80:
                            v2 = 0x2566A8;
                            goto L_EC128;
                        case 90:
                            v2 = 0x2566C8;
                            goto L_EC128;
                        case 100:
                            v2 = 0x2566E8;
                            goto L_EC128;
                        case 110:
                            v2 = 0x2566F8;
                            goto L_EC128;
                        case 120:
                            v2 = 0x256708;
                            goto L_EC128;
                        case 130:
                            v2 = 0x256718;
                            goto L_EC128;
                        case 140:
                            v2 = 0x256730;
                            goto L_EC128;
                        case 150:
                            v2 = 0x256748;
                            goto L_EC128;
                        case 160:
                            v2 = 0x256760;
                            goto L_EC128;
                        case 170:
                            v2 = 0x256770;
                            goto L_EC128;
                        case 180:
                            v2 = 0x256788;
                            goto L_EC128;
                        case 190:
                            v2 = 0x256798;
                            goto L_EC128;
                        case 200:
                            v2 = 0x2567B8;
                            goto L_EC128;
                        case 210:
                            v2 = 0x2567D8;
                            goto L_EC128;
                        case 220:
                            v2 = 0x2567F8;
                            goto L_EC128;
                        case 230:
                            v2 = 0x256808;
                            goto L_EC128;
                        case 240:
                            v2 = 0x256820;
                            goto L_EC128;
                        case 250:
                            v2 = 0x256840;
                            goto L_EC128;
                        case 260:
                            v2 = 0x256858;
                            goto L_EC128;
                        case 270:
                            v2 = 0x256878;
                            goto L_EC128;
                        case 280:
                            v2 = 0x256890;
                            goto L_EC128;
                        case 290:
                            v2 = 0x2568B0;
                            goto L_EC128;
                        case 300:
                            v2 = 0x2568C8;
                            goto L_EC128;
                        case 310:
                            v2 = 0x2568D8;
                            goto L_EC128;
                        case 320:
                            v2 = 0x256908;
                            goto L_EC128;
                        case 330:
                            v2 = 0x256928;
                            goto L_EC128;
                        case 340:
                            v2 = 0x2565E0;
                            goto L_EC128;
                    }
                    return 0;
                case 4:
                    v8 = a2 - 960;
                    if ((uint)v8 > 340U) goto L_EC124;
                    switch (v8)
                    {
                        case 0:
                            v2 = 0x256960;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x256980;
                            goto L_EC128;
                        case 20:
                            v2 = 0x256998;
                            goto L_EC128;
                        case 30:
                            v2 = 0x2569B0;
                            goto L_EC128;
                        case 40:
                            v2 = 0x2569D0;
                            goto L_EC128;
                        case 50:
                            v2 = 0x2569F0;
                            goto L_EC128;
                        case 60:
                            v2 = 0x256A10;
                            goto L_EC128;
                        case 70:
                            v2 = 0x256A30;
                            goto L_EC128;
                        case 80:
                            v2 = 0x256A50;
                            goto L_EC128;
                        case 90:
                            v2 = 0x256A68;
                            goto L_EC128;
                        case 100:
                            v2 = 0x256A88;
                            goto L_EC128;
                        case 110:
                            v2 = 0x256AA0;
                            goto L_EC128;
                        case 120:
                            v2 = 0x256AC0;
                            goto L_EC128;
                        case 130:
                            v2 = 0x256AE0;
                            goto L_EC128;
                        case 140:
                            v2 = 0x256AF8;
                            goto L_EC128;
                        case 150:
                            v2 = 0x256B08;
                            goto L_EC128;
                        case 160:
                            v2 = 0x256B28;
                            goto L_EC128;
                        case 170:
                            v2 = 0x256B48;
                            goto L_EC128;
                        case 180:
                            v2 = 0x256B68;
                            goto L_EC128;
                        case 190:
                            v2 = 0x256B80;
                            goto L_EC128;
                        case 200:
                            v2 = 0x256BA0;
                            goto L_EC128;
                        case 210:
                            v2 = 0x256BB8;
                            goto L_EC128;
                        case 220:
                            v2 = 0x256BD8;
                            goto L_EC128;
                        case 230:
                            v2 = 0x256BF0;
                            goto L_EC128;
                        case 240:
                            v2 = 0x256C08;
                            goto L_EC128;
                        case 250:
                            v2 = 0x256C20;
                            goto L_EC128;
                        case 260:
                            v2 = 0x256C48;
                            goto L_EC128;
                        case 270:
                            v2 = 0x256C60;
                            goto L_EC128;
                        case 280:
                            v2 = 0x256C80;
                            goto L_EC128;
                        case 290:
                            v2 = 0x256CA0;
                            goto L_EC128;
                        case 300:
                            v2 = 0x256CB8;
                            goto L_EC128;
                        case 310:
                            v2 = 0x256CD8;
                            goto L_EC128;
                        case 320:
                            v2 = 0x256D08;
                            goto L_EC128;
                        case 330:
                            v2 = 0x256D28;
                            goto L_EC128;
                        case 340:
                            v2 = 0x256940;
                            goto L_EC128;
                    }
                    return 0;
                case 5:
                    v7 = a2 - 960;
                    if ((uint)v7 > 340U) goto L_EC124;
                    switch (v7)
                    {
                        case 0:
                            v2 = 0x256DA8;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x256DC0;
                            goto L_EC128;
                        case 20:
                            v2 = 0x256DD8;
                            goto L_EC128;
                        case 30:
                            v2 = 0x256DE8;
                            goto L_EC128;
                        case 40:
                            v2 = 0x256E08;
                            goto L_EC128;
                        case 50:
                            v2 = 0x256E30;
                            goto L_EC128;
                        case 60:
                            v2 = 0x256E50;
                            goto L_EC128;
                        case 70:
                            v2 = 0x256E78;
                            goto L_EC128;
                        case 80:
                            v2 = 0x256E90;
                            goto L_EC128;
                        case 90:
                            v2 = 0x256EB0;
                            goto L_EC128;
                        case 100:
                            v2 = 0x256EC0;
                            goto L_EC128;
                        case 110:
                            v2 = 0x256EE0;
                            goto L_EC128;
                        case 120:
                            v2 = 0x256F00;
                            goto L_EC128;
                        case 130:
                            v2 = 0x256F08;
                            goto L_EC128;
                        case 140:
                            v2 = 0x256F20;
                            goto L_EC128;
                        case 150:
                            v2 = 0x256F38;
                            goto L_EC128;
                        case 160:
                            v2 = 0x256F50;
                            goto L_EC128;
                        case 170:
                            v2 = 0x256F70;
                            goto L_EC128;
                        case 180:
                            v2 = 0x256F88;
                            goto L_EC128;
                        case 190:
                            v2 = 0x256FA0;
                            goto L_EC128;
                        case 200:
                            v2 = 0x256FC0;
                            goto L_EC128;
                        case 210:
                            v2 = 0x256FD8;
                            goto L_EC128;
                        case 220:
                            v2 = 0x256FE8;
                            goto L_EC128;
                        case 230:
                            v2 = 0x257010;
                            goto L_EC128;
                        case 240:
                            v2 = 0x257028;
                            goto L_EC128;
                        case 250:
                            v2 = 0x257048;
                            goto L_EC128;
                        case 260:
                            v2 = 0x257060;
                            goto L_EC128;
                        case 270:
                            v2 = 0x256518;
                            goto L_EC128;
                        case 280:
                            v2 = 0x257080;
                            goto L_EC128;
                        case 290:
                            v2 = 0x2570A0;
                            goto L_EC128;
                        case 300:
                            v2 = 0x2570B8;
                            goto L_EC128;
                        case 310:
                            v2 = 0x2570D8;
                            goto L_EC128;
                        case 320:
                            v2 = 0x2570F8;
                            goto L_EC128;
                        case 330:
                            v2 = 0x257118;
                            goto L_EC128;
                        case 340:
                            v2 = 0x256D70;
                            goto L_EC128;
                    }
                    return 0;
                case 6:
                    v6 = a2 - 960;
                    if ((uint)v6 > 340U) goto L_EC124;
                    switch (v6)
                    {
                        case 0:
                            v2 = 0x257168;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x257178;
                            goto L_EC128;
                        case 20:
                            v2 = 0x257190;
                            goto L_EC128;
                        case 30:
                            v2 = 0x2571A0;
                            goto L_EC128;
                        case 40:
                            v2 = 0x2571C0;
                            goto L_EC128;
                        case 50:
                            v2 = 0x2571D8;
                            goto L_EC128;
                        case 60:
                            v2 = 0x2571F8;
                            goto L_EC128;
                        case 70:
                            v2 = 0x257220;
                            goto L_EC128;
                        case 80:
                            v2 = 0x257240;
                            goto L_EC128;
                        case 90:
                            v2 = 0x257258;
                            goto L_EC128;
                        case 100:
                            v2 = 0x257278;
                            goto L_EC128;
                        case 110:
                            v2 = 0x257298;
                            goto L_EC128;
                        case 120:
                            v2 = 0x2572B0;
                            goto L_EC128;
                        case 130:
                            v2 = 0x2572C8;
                            goto L_EC128;
                        case 140:
                            v2 = 0x2572D8;
                            goto L_EC128;
                        case 150:
                            v2 = 0x2572F0;
                            goto L_EC128;
                        case 160:
                            v2 = 0x257318;
                            goto L_EC128;
                        case 170:
                            v2 = 0x257340;
                            goto L_EC128;
                        case 180:
                            v2 = 0x257380;
                            goto L_EC128;
                        case 190:
                            v2 = 0x257398;
                            goto L_EC128;
                        case 200:
                            v2 = 0x2573B0;
                            goto L_EC128;
                        case 210:
                            v2 = 0x2573E0;
                            goto L_EC128;
                        case 220:
                            v2 = 0x257400;
                            goto L_EC128;
                        case 230:
                            v2 = 0x257420;
                            goto L_EC128;
                        case 240:
                            v2 = 0x257440;
                            goto L_EC128;
                        case 250:
                            v2 = 0x257460;
                            goto L_EC128;
                        case 260:
                            v2 = 0x257480;
                            goto L_EC128;
                        case 270:
                            v2 = 0x2574A0;
                            goto L_EC128;
                        case 280:
                            v2 = 0x2574C0;
                            goto L_EC128;
                        case 290:
                            v2 = 0x2574E8;
                            goto L_EC128;
                        case 300:
                            v2 = 0x257508;
                            goto L_EC128;
                        case 310:
                            v2 = 0x257530;
                            goto L_EC128;
                        case 320:
                            v2 = 0x257550;
                            goto L_EC128;
                        case 330:
                            v2 = 0x257578;
                            goto L_EC128;
                        case 340:
                            v2 = 0x257138;
                            goto L_EC128;
                    }
                    return 0;
                case 7:
                    v5 = a2 - 960;
                    if ((uint)v5 > 340U) goto L_EC124;
                    switch (v5)
                    {
                        case 0:
                            v2 = 0x2575B8;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x2575E0;
                            goto L_EC128;
                        case 20:
                            v2 = 0x2575F8;
                            goto L_EC128;
                        case 30:
                            v2 = 0x257618;
                            goto L_EC128;
                        case 40:
                            v2 = 0x257658;
                            goto L_EC128;
                        case 50:
                            v2 = 0x257698;
                            goto L_EC128;
                        case 60:
                            v2 = 0x2576C8;
                            goto L_EC128;
                        case 70:
                            v2 = 0x2576E8;
                            goto L_EC128;
                        case 80:
                            v2 = 0x257700;
                            goto L_EC128;
                        case 90:
                            v2 = 0x257718;
                            goto L_EC128;
                        case 100:
                            v2 = 0x257740;
                            goto L_EC128;
                        case 110:
                            v2 = 0x257758;
                            goto L_EC128;
                        case 120:
                            v2 = 0x257778;
                            goto L_EC128;
                        case 130:
                            v2 = 0x257790;
                            goto L_EC128;
                        case 140:
                            v2 = 0x2577A0;
                            goto L_EC128;
                        case 150:
                            v2 = 0x2577C8;
                            goto L_EC128;
                        case 160:
                            v2 = 0x2577E8;
                            goto L_EC128;
                        case 170:
                            v2 = 0x257808;
                            goto L_EC128;
                        case 180:
                            v2 = 0x257828;
                            goto L_EC128;
                        case 190:
                            v2 = 0x257840;
                            goto L_EC128;
                        case 200:
                            v2 = 0x257860;
                            goto L_EC128;
                        case 210:
                            v2 = 0x257880;
                            goto L_EC128;
                        case 220:
                            v2 = 0x2578A8;
                            goto L_EC128;
                        case 230:
                            v2 = 0x2578C0;
                            goto L_EC128;
                        case 240:
                            v2 = 0x257908;
                            goto L_EC128;
                        case 250:
                            v2 = 0x257928;
                            goto L_EC128;
                        case 260:
                            v2 = 0x257948;
                            goto L_EC128;
                        case 270:
                            v2 = 0x257968;
                            goto L_EC128;
                        case 280:
                            v2 = 0x257990;
                            goto L_EC128;
                        case 290:
                            v2 = 0x2579B0;
                            goto L_EC128;
                        case 300:
                            v2 = 0x2579D0;
                            goto L_EC128;
                        case 310:
                            v2 = 0x257A18;
                            goto L_EC128;
                        case 320:
                            v2 = 0x257A58;
                            goto L_EC128;
                        case 330:
                            v2 = 0x257A78;
                            goto L_EC128;
                        case 340:
                            v2 = 0x257598;
                            goto L_EC128;
                    }
                    return 0;
                case 8:
                    v4 = a2 - 960;
                    if ((uint)v4 > 340U) goto L_EC124;
                    switch (v4)
                    {
                        case 0:
                            v2 = 0x257AE0;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x257AF0;
                            goto L_EC128;
                        case 20:
                            v2 = 0x257B10;
                            goto L_EC128;
                        case 30:
                            v2 = 0x257B20;
                            goto L_EC128;
                        case 40:
                            v2 = 0x257B40;
                            goto L_EC128;
                        case 50:
                            v2 = 0x257B60;
                            goto L_EC128;
                        case 60:
                            v2 = 0x257B78;
                            goto L_EC128;
                        case 70:
                            v2 = 0x257B90;
                            goto L_EC128;
                        case 80:
                            v2 = 0x257BB0;
                            goto L_EC128;
                        case 90:
                            v2 = 0x257BE0;
                            goto L_EC128;
                        case 100:
                            v2 = 0x257C08;
                            goto L_EC128;
                        case 110:
                            v2 = 0x257C20;
                            goto L_EC128;
                        case 120:
                            v2 = 0x257C38;
                            goto L_EC128;
                        case 130:
                            v2 = 0x257C58;
                            goto L_EC128;
                        case 140:
                            v2 = 0x257C70;
                            goto L_EC128;
                        case 150:
                            v2 = 0x257CA0;
                            goto L_EC128;
                        case 160:
                            v2 = 0x257CE0;
                            goto L_EC128;
                        case 170:
                            v2 = 0x257CF8;
                            goto L_EC128;
                        case 180:
                            v2 = 0x257D18;
                            goto L_EC128;
                        case 190:
                            v2 = 0x257D48;
                            goto L_EC128;
                        case 200:
                            v2 = 0x257D60;
                            goto L_EC128;
                        case 210:
                            v2 = 0x257D80;
                            goto L_EC128;
                        case 220:
                            v2 = 0x257D90;
                            goto L_EC128;
                        case 230:
                            v2 = 0x257DA8;
                            goto L_EC128;
                        case 240:
                            v2 = 0x257DC8;
                            goto L_EC128;
                        case 250:
                            v2 = 0x257E00;
                            goto L_EC128;
                        case 260:
                            v2 = 0x257E20;
                            goto L_EC128;
                        case 270:
                            v2 = 0x257E58;
                            goto L_EC128;
                        case 280:
                            v2 = 0x257E68;
                            goto L_EC128;
                        case 290:
                            v2 = 0x257E80;
                            goto L_EC128;
                        case 300:
                            v2 = 0x257EA0;
                            goto L_EC128;
                        case 310:
                            v2 = 0x257EC8;
                            goto L_EC128;
                        case 320:
                            v2 = 0x257EE8;
                            goto L_EC128;
                        case 330:
                            v2 = 0x257F00;
                            goto L_EC128;
                        case 340:
                            v2 = 0x257A98;
                            goto L_EC128;
                    }
                    return 0;
                case 9:
                    v3 = a2 - 960;
                    if ((uint)v3 > 340U) goto L_EC124;
                    switch (v3)
                    {
                        case 0:
                            v2 = 0x257F48;
                            goto L_EC128;
                        case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                            goto L_EC124;
                        case 10:
                            v2 = 0x257F60;
                            goto L_EC128;
                        case 20:
                            v2 = 0x257F78;
                            goto L_EC128;
                        case 30:
                            v2 = 0x257F90;
                            goto L_EC128;
                        case 40:
                            v2 = 0x257FA8;
                            goto L_EC128;
                        case 50:
                            v2 = 0x257FB8;
                            goto L_EC128;
                        case 60:
                            v2 = 0x257FD0;
                            goto L_EC128;
                        case 70:
                            v2 = 0x257FF0;
                            goto L_EC128;
                        case 80:
                            v2 = 0x258018;
                            goto L_EC128;
                        case 90:
                            v2 = 0x258038;
                            goto L_EC128;
                        case 100:
                            v2 = 0x258058;
                            goto L_EC128;
                        case 110:
                            v2 = 0x258070;
                            goto L_EC128;
                        case 120:
                            v2 = 0x258098;
                            goto L_EC128;
                        case 130:
                            v2 = 0x2580A8;
                            goto L_EC128;
                        case 140:
                            v2 = 0x2580C0;
                            goto L_EC128;
                        case 150:
                            v2 = 0x2580D8;
                            goto L_EC128;
                        case 160:
                            v2 = 0x2580F0;
                            goto L_EC128;
                        case 170:
                            v2 = 0x258118;
                            goto L_EC128;
                        case 180:
                            v2 = 0x258138;
                            goto L_EC128;
                        case 190:
                            v2 = 0x258150;
                            goto L_EC128;
                        case 200:
                            v2 = 0x258168;
                            goto L_EC128;
                        case 210:
                            v2 = 0x258188;
                            goto L_EC128;
                        case 220:
                            v2 = 0x2581A8;
                            goto L_EC128;
                        case 230:
                            v2 = 0x2581C0;
                            goto L_EC128;
                        case 240:
                            v2 = 0x2581E0;
                            goto L_EC128;
                        case 250:
                            v2 = 0x258200;
                            goto L_EC128;
                        case 260:
                            v2 = 0x258220;
                            goto L_EC128;
                        case 270:
                            v2 = 0x258240;
                            goto L_EC128;
                        case 280:
                            v2 = 0x258260;
                            goto L_EC128;
                        case 290:
                            v2 = 0x258288;
                            goto L_EC128;
                        case 300:
                            v2 = 0x2582A8;
                            goto L_EC128;
                        case 310:
                            v2 = 0x2582D0;
                            goto L_EC128;
                        case 320:
                            v2 = 0x258310;
                            goto L_EC128;
                        case 330:
                            v2 = 0x258348;
                            goto L_EC128;
                        case 340:
                            v2 = 0x257F28;
                            goto L_EC128;
                    }
                    return 0;
            }
            return 0;
        L_EC118:;
            v1 = a2 - 960;
            if ((uint)v1 <= 340U)
            {
                switch (v1)
                {
                    case 0:
                        v2 = 0x255E90;
                        goto L_EC128;
                    case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329: case 331: case 332: case 333: case 334: case 335: case 336: case 337: case 338: case 339:
                        goto L_EC124;
                    case 10:
                        v2 = 0x255EA8;
                        goto L_EC128;
                    case 20:
                        v2 = 0x255EC0;
                        goto L_EC128;
                    case 30:
                        v2 = 0x255ED8;
                        goto L_EC128;
                    case 40:
                        v2 = 0x255EF0;
                        goto L_EC128;
                    case 50:
                        v2 = 0x255F08;
                        goto L_EC128;
                    case 60:
                        v2 = 0x255F20;
                        goto L_EC128;
                    case 70:
                        v2 = 0x255F40;
                        goto L_EC128;
                    case 80:
                        v2 = 0x255F60;
                        goto L_EC128;
                    case 90:
                        v2 = 0x255F78;
                        goto L_EC128;
                    case 100:
                        v2 = 0x255F98;
                        goto L_EC128;
                    case 110:
                        v2 = 0x255FB0;
                        goto L_EC128;
                    case 120:
                        v2 = 0x255FC8;
                        goto L_EC128;
                    case 130:
                        v2 = 0x255FD8;
                        goto L_EC128;
                    case 140:
                        v2 = 0x255FE8;
                        goto L_EC128;
                    case 150:
                        v2 = 0x255FF8;
                        goto L_EC128;
                    case 160:
                        v2 = 0x256010;
                        goto L_EC128;
                    case 170:
                        v2 = 0x256028;
                        goto L_EC128;
                    case 180:
                        v2 = 0x256040;
                        goto L_EC128;
                    case 190:
                        v2 = 0x256058;
                        goto L_EC128;
                    case 200:
                        v2 = 0x256070;
                        goto L_EC128;
                    case 210:
                        v2 = 0x256090;
                        goto L_EC128;
                    case 220:
                        v2 = 0x2560B0;
                        goto L_EC128;
                    case 230:
                        v2 = 0x2560C8;
                        goto L_EC128;
                    case 240:
                        v2 = 0x2560E0;
                        goto L_EC128;
                    case 250:
                        v2 = 0x256100;
                        goto L_EC128;
                    case 260:
                        v2 = 0x256120;
                        goto L_EC128;
                    case 270:
                        v2 = 0x256138;
                        goto L_EC128;
                    case 280:
                        v2 = 0x256160;
                        goto L_EC128;
                    case 290:
                        v2 = 0x256178;
                        goto L_EC128;
                    case 300:
                        v2 = 0x256198;
                        goto L_EC128;
                    case 310:
                        v2 = 0x2561B8;
                        goto L_EC128;
                    case 320:
                        v2 = 0x2561E0;
                        goto L_EC128;
                    case 330:
                        v2 = 0x256200;
                        goto L_EC128;
                    case 340:
                        v2 = 0x255E68;
                        goto L_EC128;
                }
                return 0;
            }
        }
        L_EC124:;
        v2 = 0;
        L_EC128:;
        return v2;
    }

    public static int chatter_expression(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        if ((uint)a1 <= 9U)
        {
            switch (a1)
            {
                case 0:
                    goto L_EFCD8;
                case 1:
                    goto L_EFCA4;
                case 2:
                    goto L_EFDB4;
                case 3:
                    if (a2 == 1070) goto L_EFD78;
                    if (a2 > 1070)
                    {
                        if (a2 == 1230) goto L_EFD78;
                        if (a2 > 1230)
                        {
                            if (a2 == 1270) goto L_EFD0C;
                            if (a2 > 1270) goto L_F0080;
                            if (a2 != 1240) goto L_EFCD8;
                            v3 = 2;
                            goto L_EFD7C;
                        }
                        if (a2 == 1190) goto L_EFD78;
                        if (a2 == 1200) goto L_EFD78;
                        if (a2 != 1150) goto L_EFCD8;
                        v3 = 2;
                        goto L_EFD7C;
                    }
                    if (a2 == 1020) goto L_EFD78;
                    if (a2 > 1020) goto L_F00E8;
                    if (a2 == 1000) goto L_EFD0C;
                    if (a2 != 1010) goto L_EFDE0;
                    v3 = 2;
                    goto L_EFD7C;
                case 4:
                    goto L_EFD4C;
                case 5:
                    if (a2 == 1120) goto L_EFD0C;
                    if (a2 > 1120)
                    {
                        if (a2 == 1230) goto L_EFD0C;
                        if (a2 > 1230)
                        {
                            if (a2 == 1270) goto L_EFD0C;
                            if (a2 > 1270) goto L_F0080;
                            if (a2 != 1250) goto L_EFCD8;
                            v2 = 1;
                            goto L_EFD10;
                        }
                        if (a2 == 1170) goto L_EFD0C;
                        if (a2 > 1170) goto L_F0220;
                        if (a2 != 1160) goto L_EFCD8;
                        v3 = 2;
                        goto L_EFD7C;
                    }
                    if (a2 == 1030) goto L_EFE60;
                    if (a2 > 1030) goto L_F014C;
                    if (a2 == 1000) goto L_EFD0C;
                    if (a2 > 1000)
                    {
                        if (a2 != 1010) goto L_EFE1C;
                        v3 = 2;
                        goto L_EFD7C;
                    }
                    if (a2 != 990) goto L_EFCD8;
                    v2 = 1;
                    goto L_EFD10;
                case 6:
                    goto L_EFE2C;
                case 7:
                    goto L_EFDF0;
                case 8:
                    goto L_EFE68;
                case 9:
                    goto L_EFCE4;
            }
            return 0;
        L_EFCA4:;
            if (a2 == 1110) goto L_EFD0C;
            if (a2 > 1110)
            {
                if (a2 == 1230) goto L_EFE60;
                if (a2 > 1230) goto L_F010C;
                if (a2 == 1170) goto L_EFD78;
                if (a2 > 1170)
                {
                    if (a2 == 1200) goto L_EFD78;
                    if (a2 != 1210) goto L_EFCD8;
                    v1 = 3;
                    goto L_EFCDC;
                }
                if (a2 == 1140) goto L_EFE60;
                if (a2 != 1150) goto L_EFCD8;
                v1 = 3;
                goto L_EFCDC;
            }
            if (a2 == 1040) goto L_EFD0C;
            if (a2 > 1040)
            {
                if (a2 == 1070) goto L_EFD78;
                if (a2 > 1070) goto L_F0250;
                if (a2 != 1050) goto L_F00FC;
                v2 = 1;
                goto L_EFD10;
            }
            if (a2 == 980) goto L_EFD0C;
            if (a2 > 980) goto L_F0238;
            if (a2 == 960) goto L_EFD0C;
            if (a2 == 970) goto L_EFD0C;
        }
        L_EFCD8:;
        v1 = 0;
        L_EFCDC:;
        return v1;
        L_EFCE4:;
        if (a2 != 1110)
        {
            if (a2 > 1110)
            {
                if (a2 == 1230) goto L_EFD78;
                if (a2 > 1230) goto L_F0058;
                if (a2 == 1190) goto L_EFD78;
                if (a2 == 1200) goto L_EFE60;
                if (a2 != 1170) goto L_EFCD8;
                v3 = 2;
                goto L_EFD7C;
            }
            if (a2 == 1010) goto L_EFD78;
            if (a2 > 1010)
            {
                if (a2 == 1030) goto L_EFD78;
                if (a2 > 1030) goto L_F0158;
                if (a2 != 1020) goto L_EFCD8;
                v1 = 3;
                goto L_EFCDC;
            }
            if (a2 != 990)
            {
                if (a2 != 1000) goto L_EFDE0;
            }
        }
        L_EFD0C:;
        v2 = 1;
        L_EFD10:;
        return v2;
        L_EFD4C:;
        if (a2 == 1080) goto L_EFD0C;
        if (a2 > 1080)
        {
            if (a2 == 1230) goto L_EFD78;
            if (a2 > 1230) goto L_F0058;
            if (a2 == 1100) goto L_EFE60;
            if (a2 > 1100)
            {
                if (a2 == 1180) goto L_EFE60;
                if (a2 != 1220) goto L_EFCD8;
                v3 = 2;
                goto L_EFD7C;
            }
            if (a2 != 1090) goto L_EFCD8;
            v2 = 1;
            goto L_EFD10;
        }
        if (a2 == 1020) goto L_EFD78;
        if (a2 <= 1020) goto L_EFEA4;
        if (a2 == 1050) goto L_EFD0C;
        if (a2 > 1050) goto L_F0098;
        L_EFD70:;
        if (a2 != 1030) goto L_EFCD8;
        L_EFD78:;
        v3 = 2;
        L_EFD7C:;
        return v3;
        L_EFDB4:;
        if (a2 == 1100) goto L_EFD0C;
        if (a2 > 1100)
        {
            if (a2 == 1200) goto L_EFD78;
            if (a2 > 1200)
            {
                if (a2 == 1260) goto L_EFE60;
                if (a2 > 1260)
                {
                    if (a2 == 1290) goto L_EFD78;
                    if (a2 == 1300) goto L_EFD78;
                    if (a2 != 1270) goto L_EFCD8;
                    v2 = 1;
                    goto L_EFD10;
                }
                if (a2 == 1220) goto L_EFD78;
                if (a2 != 1240) goto L_EFCD8;
                v2 = 1;
                goto L_EFD10;
            }
            if (a2 == 1160) goto L_EFD78;
            if (a2 > 1160)
            {
                if (a2 == 1170) goto L_EFD78;
                if (a2 != 1190) goto L_EFCD8;
                v3 = 2;
                goto L_EFD7C;
            }
            if (a2 == 1110) goto L_EFD0C;
            if (a2 != 1130) goto L_EFCD8;
            v1 = 3;
            goto L_EFCDC;
        }
        if (a2 == 1020) goto L_EFE60;
        if (a2 > 1020)
        {
            if (a2 == 1050) goto L_EFD0C;
            if (a2 > 1050)
            {
                if (a2 == 1070) goto L_EFE60;
                if (a2 != 1090) goto L_F00FC;
                v2 = 1;
                goto L_EFD10;
            }
            if (a2 != 1030) goto L_EFE94;
            v3 = 2;
            goto L_EFD7C;
        }
        if (a2 == 990) goto L_EFD0C;
        if (a2 > 990) goto L_EFEB0;
        if (a2 == 960) goto L_EFD0C;
        L_EFDE0:;
        if (a2 != 980) goto L_EFCD8;
        v2 = 1;
        goto L_EFD10;
        L_EFDF0:;
        if (a2 == 1160) goto L_EFD78;
        if (a2 > 1160)
        {
            if (a2 == 1230) goto L_EFE60;
            if (a2 > 1230)
            {
                if (a2 == 1270) goto L_EFD0C;
                if (a2 > 1270) goto L_F0080;
                if (a2 == 1240) goto L_EFE60;
                if (a2 != 1250) goto L_EFCD8;
                v1 = 3;
                goto L_EFCDC;
            }
            if (a2 == 1200) goto L_EFE60;
            if (a2 > 1200)
            {
                if (a2 == 1210) goto L_EFD78;
                if (a2 != 1220) goto L_EFCD8;
                v1 = 3;
                goto L_EFCDC;
            }
            if (a2 == 1180) goto L_EFD78;
            if (a2 != 1190) goto L_EFCD8;
            v1 = 3;
            goto L_EFCDC;
        }
        if (a2 == 1030) goto L_EFD78;
        if (a2 > 1030)
        {
            if (a2 == 1100) goto L_EFE60;
            if (a2 <= 1100) goto L_F0098;
            if (a2 != 1110) goto L_EFFC0;
            v2 = 1;
            goto L_EFD10;
        }
        if (a2 == 990) goto L_EFD0C;
        if (a2 <= 990) goto L_EFDE0;
        if (a2 == 1000) goto L_EFD0C;
        L_EFE1C:;
        if (a2 != 1020) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_EFE2C:;
        if (a2 != 1130)
        {
            if (a2 > 1130)
            {
                if (a2 == 1250) goto L_EFE60;
                if (a2 > 1250) goto L_F0074;
                if (a2 == 1180) goto L_EFD78;
                if (a2 > 1180) goto L_F0220;
                if (a2 != 1160) goto L_EFCD8;
                v2 = 1;
                goto L_EFD10;
            }
            if (a2 == 1020) goto L_EFD78;
            if (a2 <= 1020) goto L_EFEA4;
            if (a2 == 1040) goto L_EFD0C;
            if (a2 <= 1040) goto L_F0240;
            if (a2 == 1060) goto L_EFD78;
            if (a2 != 1080) goto L_EFCD8;
        }
        L_EFE60:;
        v1 = 3;
        goto L_EFCDC;
        L_EFE68:;
        if (a2 == 1090) goto L_EFD0C;
        if (a2 > 1090) goto L_EFFA0;
        if (a2 == 1020) goto L_EFD78;
        if (a2 <= 1020) goto L_EFEA4;
        if (a2 == 1050) goto L_EFD0C;
        if (a2 > 1050) goto L_F0098;
        if (a2 == 1030) goto L_EFE60;
        L_EFE94:;
        if (a2 != 1040) goto L_EFCD8;
        v2 = 1;
        goto L_EFD10;
        L_EFEA4:;
        if (a2 == 990) goto L_EFD0C;
        if (a2 <= 990) goto L_EFDE0;
        L_EFEB0:;
        if (a2 == 1000) goto L_EFD0C;
        if (a2 != 1010) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_EFFA0:;
        if (a2 == 1180) goto L_EFE60;
        if (a2 > 1180)
        {
            if (a2 == 1270) goto L_EFD0C;
            if (a2 > 1270) goto L_F0080;
            if (a2 != 1230) goto L_F0064;
            v3 = 2;
            goto L_EFD7C;
        }
        if (a2 == 1110) goto L_EFD0C;
        if (a2 <= 1110) goto L_F0258;
        if (a2 == 1130) goto L_EFD78;
        L_EFFC0:;
        if (a2 != 1140) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_F0058:;
        if (a2 == 1270) goto L_EFD0C;
        if (a2 > 1270) goto L_F0080;
        L_F0064:;
        if (a2 != 1240) goto L_EFCD8;
        v1 = 3;
        goto L_EFCDC;
        L_F0074:;
        if (a2 == 1270) goto L_EFD0C;
        if (a2 <= 1270) goto L_F0120;
        L_F0080:;
        if (a2 == 1290) goto L_EFD78;
        if (a2 != 1300) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_F0098:;
        if (a2 == 1060) goto L_EFD78;
        L_F00A0:;
        if (a2 != 1070) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_F00E8:;
        if (a2 == 1040) goto L_EFD0C;
        if (a2 <= 1040) goto L_EFD70;
        if (a2 == 1050) goto L_EFE60;
        L_F00FC:;
        if (a2 != 1060) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_F010C:;
        if (a2 == 1270) goto L_EFD0C;
        if (a2 > 1270) goto L_F0080;
        if (a2 == 1250) goto L_EFE60;
        L_F0120:;
        if (a2 != 1260) goto L_EFCD8;
        v1 = 3;
        goto L_EFCDC;
        L_F014C:;
        if (a2 == 1050) goto L_EFD0C;
        if (a2 <= 1050) goto L_EFE94;
        L_F0158:;
        if (a2 != 1060) goto L_F00A0;
        v1 = 3;
        goto L_EFCDC;
        L_F0220:;
        if (a2 == 1190) goto L_EFD78;
        if (a2 != 1200) goto L_EFCD8;
        v3 = 2;
        goto L_EFD7C;
        L_F0238:;
        if (a2 == 1010) goto L_EFD78;
        L_F0240:;
        if (a2 != 1030) goto L_EFCD8;
        v2 = 1;
        goto L_EFD10;
        L_F0250:;
        if (a2 == 1080) goto L_EFE60;
        L_F0258:;
        if (a2 != 1100) goto L_EFCD8;
        v2 = 1;
        goto L_EFD10;
    }

    public static void chatter_name_colour(int a1)
    {
        if ((uint)a1 <= 9U)
        {
            switch (a1)
            {
                case 0:
                    goto L_F0368;
                case 1:
                    chr_config_value(1);
                    goto L_F0374;
                case 2:
                    chr_config_value(2);
                    goto L_F0374;
                case 3:
                    chr_config_value(3);
                    goto L_F0374;
                case 4:
                    chr_config_value(4);
                    goto L_F0374;
                case 5:
                    chr_config_value(5);
                    goto L_F0374;
                case 6:
                    chr_config_value(10);
                    goto L_F0374;
                case 7:
                    chr_config_value(11);
                    goto L_F0374;
                case 8:
                    chr_config_value(12);
                    goto L_F0374;
                case 9:
                    chr_config_value(13);
                    goto L_F0374;
            }
            return;
        }
        L_F0368:;
        chr_config_value(0);
        L_F0374:;
    }

    public static void voice_stop()
    {
        snd_stop_kind(3, 0);
    }

    public static void bgm_stop_fade()
    {
        snd_stop_kind(1, 0);
    }

    public static void bgm_handle_a(int a1)
    {
        if (a1 != 1)
        {
            snd_stub(I32(2822480), 0);
            return;
        }
        snd_stub(I32(2822480), 1);
    }

    public static void bgm_handle_b(int a1)
    {
        if (a1 != 1)
        {
            snd_pause(I32(2822480), 0);
            return;
        }
        snd_pause(I32(2822480), 1);
    }

    public static void bgm_play(int a1)
    {
        int v1 = 0;
        int sp = Enter(208);
        sprintf(sp + 112, 0x258360, a1, 0);
        v1 = snd_play(0, sp + 112, 1, 1, 0, 0);
        W32(2822480, v1);
        Leave(208);
    }

    public static void unlock_record(int a1)
    {
        if (a1 != 1)
        {
            return;
        }
        flag_set_table(68, 1);
    }

    public static void progress_flag(int a1)
    {
        flag_progress(a1);
    }
}
