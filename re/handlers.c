
//==== fn 427  sub_56B1C0 ====

int __stdcall sub_56B1C0(_DWORD *a1, int a2)
{
  unsigned int v2; // esi
  int v3; // edi
  int v5; // eax
  _DWORD *v6; // ecx
  unsigned int v7; // edx
  char *v8; // ecx
  _DWORD *v9; // eax
  int v10; // [esp+Ch] [ebp-Ch]
  unsigned int v11; // [esp+10h] [ebp-8h]
  int v12; // [esp+14h] [ebp-4h]

  v2 = *(_DWORD *)(a2 + 16);
  v3 = 0;
  v11 = v2;
  v10 = a1[4] - v2 + 1;
  v12 = 0;
  if ( v10 <= 0 )
    return -1;
  while ( 1 )
  {
    v5 = sub_40AA20(0);
    v6 = a1;
    v7 = a1[5];
    if ( v7 >= 0x10 )
      v6 = (_DWORD *)*a1;
    v8 = (char *)v6 + v3;
    if ( v2 < 4 )
      break;
    while ( *(_DWORD *)v8 == *(_DWORD *)v5 )
    {
      v2 -= 4;
      v5 += 4;
      v8 += 4;
      if ( v2 < 4 )
        goto LABEL_9;
    }
LABEL_15:
    if ( v7 < 0x10 )
      v9 = a1;
    else
      v9 = (_DWORD *)*a1;
    if ( isleadbyte(*((unsigned __int8 *)v9 + v3)) )
      ++v3;
    ++v12;
    if ( ++v3 >= v10 )
      return -1;
    v2 = v11;
  }
LABEL_9:
  if ( v2 && (*(_BYTE *)v5 != *v8 || v2 > 1 && (*(_BYTE *)(v5 + 1) != v8[1] || v2 > 2 && *(_BYTE *)(v5 + 2) != v8[2])) )
    goto LABEL_15;
  return v12;
}

// strings: 

//==== fn 90  sub_57CA60 ====

int __usercall sub_57CA60@<eax>(int a1@<ecx>, int a2@<esi>)
{
  int result; // eax
  bool v3; // zf

  result = sub_401740(&dword_7F1418);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a2;
  if ( v3 )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0(a1);
      atexit(sub_636A00);
    }
    return sub_558CA0(a2);
  }
  return result;
}

// strings: 

//==== fn 426  sub_56B330 ====

int __stdcall sub_56B330(int a1, int a2, int a3)
{
  int v3; // esi
  void *v5; // [esp+Ch] [ebp-1Ch]
  unsigned int v6; // [esp+20h] [ebp-8h]

  sub_56B2E0();
  sub_40A6F0(-1);
  v3 = sub_56B2E0();
  if ( v6 >= 0x10 )
    operator delete(v5);
  sub_40A6F0(v3);
  return a1;
}

// strings: 

//==== fn 425  sub_56B3A0 ====

_DWORD *__thiscall sub_56B3A0(void *this, _DWORD *a2, int a3, int a4)
{
  int v4; // esi
  void *v6; // [esp+Ch] [ebp-2Ch]
  unsigned int v7; // [esp+20h] [ebp-18h]
  int v8; // [esp+44h] [ebp+Ch]

  a2[5] = 15;
  a2[4] = 0;
  *(_BYTE *)a2 = 0;
  sub_401D30(this, 0, -1);
  v8 = sub_56B2E0();
  sub_40A6F0(-1);
  v4 = sub_56B2E0();
  if ( v7 >= 0x10 )
    operator delete(v6);
  sub_401CA0(v8, v4);
  return a2;
}

// strings: sub_401CA0: invalid string position | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 93  sub_50D610 ====

_DWORD *__fastcall sub_50D610(_DWORD *a1, int a2, int a3, int a4)
{
  _DWORD *result; // eax
  int v7; // eax
  int v8; // ebx
  unsigned int v9; // ecx
  unsigned int v10; // edx
  _DWORD *v11; // eax
  void **v12; // eax
  int v13; // eax
  bool v14; // cf
  void **v15; // ecx
  char *v16; // eax
  char *v17; // eax
  char *v18; // eax
  char *v19; // eax
  char *v20; // eax
  char *v21; // eax
  _DWORD *v22; // eax
  int v23; // esi
  _DWORD *v24; // eax
  int v25; // edi
  unsigned int v26; // ebx
  unsigned int v27; // eax
  int v28; // eax
  bool v29; // zf
  int v30; // eax
  int v31; // eax
  _DWORD *v32; // eax
  _DWORD *v33; // esi
  _DWORD *i; // ebx
  void *v35[4]; // [esp+10h] [ebp-30h] BYREF
  unsigned int v36; // [esp+20h] [ebp-20h]
  unsigned int v37; // [esp+24h] [ebp-1Ch]
  _DWORD *v38; // [esp+2Ch] [ebp-14h] BYREF
  _DWORD *v39; // [esp+30h] [ebp-10h]
  int v40; // [esp+3Ch] [ebp-4h]
  char v41; // [esp+4Ch] [ebp+Ch]
  char *v42; // [esp+4Ch] [ebp+Ch]

  result = (_DWORD *)sub_50CF00(a3, a4, a1);
  if ( byte_8295ED )
  {
    if ( a3 < 0 )
      return result;
    v7 = sub_40C3E0(&unk_762D4C, 2);
    if ( v7 != -1 )
    {
      v8 = v7 + 2;
      v9 = 15;
      v37 = 15;
      v36 = 0;
      LOBYTE(v35[0]) = 0;
      v40 = 0;
      v10 = a1[5];
      while ( 1 )
      {
        if ( v10 < 0x10 )
          v11 = a1;
        else
          v11 = (_DWORD *)*a1;
        v41 = *((_BYTE *)v11 + v8);
        v12 = (void **)v35[0];
        if ( v9 < 0x10 )
          v12 = v35;
        v13 = (int)v12 + v36;
        v14 = v9 < 0x10;
        v15 = (void **)v35[0];
        if ( v14 )
          v15 = v35;
        if ( v13 )
          v13 -= (int)v15;
        sub_40AA70(v13, 1u, v41);
        v10 = a1[5];
        ++v8;
        v16 = v10 < 0x10 ? (char *)a1 : (char *)*a1;
        if ( v16[v8] < 48 || (v10 < 0x10 ? (v17 = (char *)a1) : (v17 = (char *)*a1), v17[v8] > 57) )
        {
          v18 = v10 < 0x10 ? (char *)a1 : (char *)*a1;
          if ( v18[v8] < 65 || (v10 < 0x10 ? (v19 = (char *)a1) : (v19 = (char *)*a1), v19[v8] > 90) )
          {
            v20 = v10 < 0x10 ? (char *)a1 : (char *)*a1;
            if ( v20[v8] < 97 || (v10 < 0x10 ? (v21 = (char *)a1) : (v21 = (char *)*a1), v21[v8] > 122) )
            {
              v22 = v10 < 0x10 ? a1 : (_DWORD *)*a1;
              if ( *((_BYTE *)v22 + v8) != 95 )
                break;
            }
          }
        }
        v9 = v37;
      }
      v23 = a3;
      if ( a3 )
      {
        v24 = (char *)dword_83BD88 + 92 * a3;
        do
        {
          if ( *(v24 - 23) != *v24 )
            break;
          v24 -= 23;
          --v23;
        }
        while ( v23 );
      }
      v25 = (dword_83BD8C - (int)dword_83BD88) / 92;
      if ( v23 < v25 )
      {
        v42 = (char *)dword_83BD88 + 92 * v23 + 4;
        while ( 1 )
        {
          v26 = *((_DWORD *)v42 + 4);
          v27 = v36;
          if ( v36 >= v26 )
            v27 = *((_DWORD *)v42 + 4);
          v28 = sub_4018F0(v27);
          v29 = v28 == 0;
          if ( !v28 )
          {
            if ( v36 >= v26 )
              v30 = v36 != v26;
            else
              v30 = -1;
            v29 = v30 == 0;
          }
          if ( v29 )
            break;
          v42 += 92;
          if ( ++v23 >= v25 )
            goto LABEL_60;
        }
        a3 = v23;
      }
LABEL_60:
      v40 = -1;
      if ( v37 >= 0x10 )
        operator delete(v35[0]);
    }
    v31 = sub_40FB50(&dword_7DB4E4, &dword_83FEA0);
    if ( *(_DWORD *)(v31 + 148) )
    {
      v32 = *(_DWORD **)(v31 + 156);
      v38 = v32;
      if ( v32 )
      {
        v39 = (_DWORD *)*v32;
        goto LABEL_67;
      }
    }
    else
    {
      v38 = 0;
    }
    v39 = 0;
LABEL_67:
    result = &v38;
    v33 = v39;
    for ( i = v38; v33; v33 = result != i ? result : 0 )
    {
      if ( *(_DWORD *)(sub_401740(&dword_7D98E4) + 28) != a3
        && *((_DWORD *)dword_83BD88 + 23 * *(_DWORD *)(sub_401740(&dword_7D98E4) + 28)) == *((_DWORD *)dword_83BD88
                                                                                           + 23 * a3) )
      {
        *(_DWORD *)(sub_401740(&dword_7D98E4) + 28) = a3;
      }
      for ( result = (_DWORD *)*v33; !result; ++i )
        result = (_DWORD *)i[1];
    }
    return result;
  }
  dword_829624 = 4;
  dword_829924 = 0;
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v40 = -1;
  }
  result = (_DWORD *)sub_558F30((int)&dword_82947C, a2, (void *)a3, a4, (int)a1, 1);
  if ( dword_82A1A0 )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
      v40 = -1;
    }
    result = (_DWORD *)sub_401740(&dword_7BF1AC);
    if ( result[7] || (result = (_DWORD *)sub_5519C0(), (_BYTE)result) )
      byte_82956C = 1;
  }
  return result;
}

// strings: @h | sub_50CF00: @n | sub_40AA70: invalid string position | sub_40AA70: string too long | sub_40AA70: string too long

//==== fn 252  sub_546880 ====

int __userpurge sub_546880@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // si
  int result; // eax
  int v10; // eax
  bool v11; // zf
  _DWORD *v12; // eax
  int v13; // esi
  int v14; // ecx
  _DWORD *v15; // eax
  int v16; // esi
  int v17; // ecx
  _DWORD v18[7]; // [esp+10h] [ebp-1Ch]

  v6 = a3;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  sub_40FE30(v7);
  v18[0] = 0;
  v18[1] = 16;
  v18[2] = 32;
  v18[3] = 128;
  v18[4] = 256;
  v18[5] = 512;
  v18[6] = 0x100000;
  a3 = v18[a4];
  v10 = sub_401740(&dword_7E894C);
  *(_DWORD *)(v10 + 28) = a3;
  result = sub_401740(&dword_7E8968);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = (a1 << 8) / 100;
  if ( v11 )
  {
    if ( a5 )
    {
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( v6 == 1 )
          v16 = 1;
        else
          v16 = 3 * (unsigned __int16)v6 / 5;
      }
      else
      {
        if ( v6 == 1 )
          v17 = 1;
        else
          v17 = 3 * (unsigned __int16)v6 / 5;
        v16 = v17 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a2);
      result = sub_4F6190(v16, v6 & 0xFFFF0000, a3);
    }
    else
    {
      v12 = (_DWORD *)sub_4104B0(&a2);
      sub_4F81E0(*v12);
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( v6 == 1 )
          v13 = 1;
        else
          v13 = 3 * (unsigned __int16)v6 / 5;
      }
      else
      {
        if ( v6 == 1 )
          v14 = 1;
        else
          v14 = 3 * (unsigned __int16)v6 / 5;
        v13 = v14 * (32 - dword_82A13C) / 16;
      }
      v15 = (_DWORD *)sub_4104B0(&a2);
      result = sub_4F56C0(*v15, v13, a3);
    }
    if ( a6 )
    {
      dword_829624 = 512;
      dword_829548 = 14;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 226  sub_549B80 ====

int __userpurge sub_549B80@<eax>(
        int a1@<ecx>,
        int a2@<eax>,
        int a3,
        int a4,
        int a5,
        int a6,
        void *a7,
        void *a8,
        int a9)
{
  return sub_549680(a3, a4, 0, 0, a5, a6, a7, a8, a9, a1, a2);
}

// strings: 

//==== fn 91  sub_57C910 ====

int sub_57C910()
{
  int result; // eax

  sub_414BC0();
  result = sub_40CEC0();
  if ( !byte_8295ED )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_558B30();
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_558B90(&dword_82947C);
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_558A70();
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_558AD0();
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    return sub_558A10();
  }
  return result;
}

// strings: 

//==== fn 296  sub_58ACB0 ====

void __stdcall sub_58ACB0(int a1, _DWORD **a2)
{
  struct _EXCEPTION_REGISTRATION_RECORD *ExceptionList; // eax
  char v3; // bl
  _DWORD **v4; // esi
  _DWORD **v5; // eax
  _DWORD **v6; // esi
  _DWORD *v7; // edi
  int v8; // esi
  int v9; // esi
  _DWORD **v10; // eax
  _DWORD *v11; // eax
  _DWORD *v12; // eax
  _DWORD *v13; // edi
  int v14; // esi
  _DWORD **v15; // eax
  int v16[4]; // [esp+0h] [ebp-38h] BYREF
  void *v17[9]; // [esp+10h] [ebp-28h] BYREF
  int v18; // [esp+34h] [ebp-4h]

  v18 = -1;
  ExceptionList = NtCurrentTeb()->NtTib.ExceptionList;
  v17[8] = &loc_59D149;
  v17[7] = ExceptionList;
  v3 = (char)a2;
  if ( a1 < 0 )
  {
    sub_414400();
    if ( byte_8295ED )
    {
      v4 = (_DWORD **)dword_83D4FC;
      v5 = *(_DWORD ***)dword_83D4FC;
      a2 = v5;
      if ( v5 != dword_83D4FC )
      {
        do
        {
          if ( v5[4] )
          {
            (*(void (__thiscall **)(_DWORD *))(*v5[4] + 48))(v5[4]);
            v4 = (_DWORD **)dword_83D4FC;
          }
          sub_4132D0();
          v5 = a2;
        }
        while ( a2 != v4 );
      }
    }
    else if ( v3 )
    {
      v6 = (_DWORD **)dword_83D4FC;
      v7 = *(_DWORD **)dword_83D4FC;
      a2 = (_DWORD **)v7;
      if ( v7 != dword_83D4FC )
      {
        do
        {
          if ( v7[4] )
          {
            v8 = v7[4];
            if ( *(_DWORD *)(v8 + 444) || (*(unsigned __int8 (__thiscall **)(_DWORD))(*(_DWORD *)v8 + 84))(v7[4]) )
            {
              v16[0] = 57;
              sub_42F6F0((char *)(v8 + 428), (int)v16);
            }
            else
            {
              (*(void (__thiscall **)(int))(*(_DWORD *)v8 + 48))(v8);
            }
            v9 = v7[4];
            if ( v9 )
            {
              v10 = (_DWORD **)v7[5];
              if ( v10 != *(_DWORD ***)(v9 + 380) )
              {
                *v10[1] = *v10;
                (*v10)[1] = v10[1];
                operator delete(v10);
                --*(_DWORD *)(v9 + 384);
              }
            }
            v7[4] = 0;
            v6 = (_DWORD **)dword_83D4FC;
          }
          sub_4132D0();
          v7 = a2;
        }
        while ( a2 != v6 );
      }
    }
    else
    {
      sub_4F14B0();
      sub_4F0B90();
    }
    return;
  }
  if ( !(unsigned __int8)sub_40FFB0(a1) )
  {
    nullsub_1();
    return;
  }
  sub_40DFA0(v17);
  v18 = 0;
  sub_40FB50(&dword_7DF010, &dword_83FEA0);
  sub_414400();
  v18 = -1;
  if ( v17[5] >= (void *)0x10 )
    operator delete(v17[0]);
  if ( byte_8295ED )
  {
    if ( !*(_DWORD *)sub_410590(&a1) )
      return;
    v11 = (_DWORD *)sub_410590(&a1);
    goto LABEL_29;
  }
  v11 = (_DWORD *)sub_410590(&a1);
  if ( !v3 )
  {
LABEL_29:
    (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v11 + 48))(*v11);
    return;
  }
  sub_4F4BD0();
  v12 = (_DWORD *)sub_410590(&a1);
  v13 = v12;
  v14 = *v12;
  if ( *v12 )
  {
    v15 = (_DWORD **)v12[1];
    if ( v15 != *(_DWORD ***)(v14 + 380) )
    {
      *v15[1] = *v15;
      (*v15)[1] = v15[1];
      operator delete(v15);
      --*(_DWORD *)(v14 + 384);
    }
  }
  *v13 = 0;
}

// strings: sub_4F14B0: list<T> too long

//==== fn 233  sub_548EC0 ====

int __userpurge sub_548EC0@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // si
  int result; // eax
  int v10; // eax
  bool v11; // zf
  int v12; // esi
  int v13; // ecx
  _DWORD *v14; // eax

  v6 = a4;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  sub_40FE30(v7);
  v10 = sub_401740(&dword_7E8540);
  *(_DWORD *)(v10 + 28) = a3;
  result = sub_401740(&dword_7E855C);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v6;
  if ( v11 )
  {
    if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
    {
      if ( a1 == 1 )
        v12 = 1;
      else
        v12 = 3 * (unsigned __int16)a1 / 5;
    }
    else
    {
      if ( a1 == 1 )
        v13 = 1;
      else
        v13 = 3 * (unsigned __int16)a1 / 5;
      v12 = v13 * (32 - dword_82A13C) / 16;
    }
    v14 = (_DWORD *)sub_4104B0(&a2);
    result = sub_54C430(*v14, v12, a1 & 0xFFFF0000, v6, a5);
    if ( a6 )
    {
      dword_829624 = 512;
      dword_829548 = 1;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 127  sub_50F100 ====

int __stdcall sub_50F100(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521DE0(
               a1,
               0,
               100,
               100,
               dword_83A8B8 / 2,
               dword_83A8BC / 2,
               0,
               100,
               100,
               dword_83A8B8 / 2,
               dword_83A8BC / 2,
               1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 155  sub_50F6F0 ====

int __stdcall sub_50F6F0(int a1, int a2, int a3, char a4)
{
  int result; // eax
  _BYTE v5[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v5) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_522360(a1, a2, a3);
    if ( !a4 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 141  sub_50E880 ====

int __stdcall sub_50E880(
        int a1,
        int a2,
        int a3,
        int a4,
        int a5,
        int a6,
        int a7,
        int a8,
        int a9,
        int a10,
        int a11,
        char a12)
{
  int result; // eax
  _BYTE v13[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v13) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521DE0(a1, a2, a3, a4, a5, a6, a7, a8, a9, a10, a11, 1);
    if ( !a12 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 165  sub_50F5D0 ====

int __stdcall sub_50F5D0(int a1, int a2, char a3)
{
  int result; // eax
  _BYTE v4[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v4) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_522260(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 297  sub_58AB50 ====

int __userpurge sub_58AB50@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // di
  int result; // eax
  int v10; // eax
  bool v11; // zf
  _DWORD *v12; // eax
  _DWORD *v13; // eax
  int v14; // edi

  v6 = a4;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v7);
  v10 = sub_401740(&dword_7DD410);
  *(_DWORD *)(v10 + 28) = a3;
  *(_DWORD *)(sub_401740(&dword_7DD42C) + 28) = v6;
  *(_DWORD *)(sub_401740(&dword_7DD4D4) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7DD4F0) + 28) = 0;
  result = sub_401740(&dword_7DD50C);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v11 )
  {
    if ( a5 )
    {
      if ( a1 == 1 )
        v14 = 1;
      else
        v14 = 3 * (unsigned __int16)a1 / 5;
      sub_410590(&a2);
      result = sub_4F7430(v14, a1 & 0xFFFF0000, a3);
    }
    else
    {
      v12 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v12);
      v13 = (_DWORD *)sub_410590(&a2);
      result = sub_4F6A30(*v13, a1 & 0xFFFF0000, v6);
    }
    if ( a6 )
    {
      dword_829624 = 0x80000;
      dword_829540 = 1;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 109  sub_50BDB0 ====

_DWORD *__userpurge sub_50BDB0@<eax>(int a1@<edi>, int a2, int a3, int a4, int a5)
{
  int v5; // esi
  int v6; // esi
  int v7; // esi
  int v8; // esi
  int v9; // esi
  int v10; // esi
  int v11; // esi
  int v12; // esi
  int v13; // esi
  int v14; // esi
  int v15; // esi
  int v16; // esi
  int v17; // esi
  _DWORD *result; // eax
  int v19; // esi

  *(_DWORD *)(sub_401740(&dword_7EC2D4) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7EC2F0) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7EC408) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7EC424) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7EC440) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7ED550) + 28) = 0;
  *(_DWORD *)(sub_401740(&dword_7EC2B8) + 28) = a1;
  *(_DWORD *)(sub_401740(&dword_7EC30C) + 28) = a2;
  *(_DWORD *)(sub_401740(&dword_7EC328) + 28) = a3;
  *(_DWORD *)(sub_401740(&dword_7EC344) + 28) = a4;
  *(_DWORD *)(sub_401740(&dword_7EC360) + 28) = a5;
  *(_DWORD *)(sub_401740(&dword_7EC37C) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7EC398) + 28) = 256;
  v5 = dword_83A8B8 / 2;
  *(_DWORD *)(sub_401740(&dword_7EC3B4) + 28) = v5;
  v6 = dword_83A8BC / 2;
  *(_DWORD *)(sub_401740(&dword_7EC3D0) + 28) = v6;
  if ( dword_83A914 != 99999 )
  {
    v7 = dword_83A914;
    *(_DWORD *)(sub_401740(&dword_7EC4B0) + 28) = v7;
  }
  v8 = dword_83A918;
  if ( dword_83A918 != 99999 )
    *(_DWORD *)(sub_401740(&dword_7EC4CC) + 28) = v8;
  if ( dword_83A91C != 99999 )
  {
    v9 = (dword_83A91C << 8) / 100;
    *(_DWORD *)(sub_401740(&dword_7EC4E8) + 28) = v9;
  }
  if ( dword_83A920 != 99999 )
  {
    v10 = (dword_83A920 << 8) / 100;
    *(_DWORD *)(sub_401740(&dword_7EC504) + 28) = v10;
  }
  v11 = dword_83A924;
  if ( dword_83A924 != 99999 )
    *(_DWORD *)(sub_401740(&dword_7EC520) + 28) = v11;
  v12 = dword_83A928;
  if ( dword_83A928 != 99999 )
    *(_DWORD *)(sub_401740(&dword_7EC53C) + 28) = v12;
  if ( dword_83A92C != 99999 )
  {
    v13 = (dword_83A92C << 8) / 100;
    *(_DWORD *)(sub_401740(&dword_7EC558) + 28) = v13;
  }
  v14 = dword_83A930;
  if ( dword_83A930 != 99999 )
    *(_DWORD *)(sub_401740(&dword_7EC574) + 28) = v14;
  v15 = dword_83A934;
  if ( dword_83A934 != 99999 )
    *(_DWORD *)(sub_401740(&dword_7EC590) + 28) = v15;
  if ( dword_83A938 != 99999 )
  {
    v16 = (dword_83A938 << 16) / 257 + (dword_83A938 << 16);
    *(_DWORD *)(sub_401740(&dword_7EC5AC) + 28) = v16;
  }
  if ( dword_83A93C != 99999 )
  {
    v17 = (dword_83A93C << 16) / 257 + (dword_83A93C << 16);
    *(_DWORD *)(sub_401740(&dword_7EC5C8) + 28) = v17;
  }
  result = (_DWORD *)dword_83A940;
  if ( dword_83A940 != 99999 )
  {
    v19 = (dword_83A940 << 16) / 257 + (dword_83A940 << 16);
    result = (_DWORD *)sub_401740(&dword_7EC5E4);
    result[7] = v19;
  }
  if ( a1 >= 0 )
  {
    result = dword_83A5F0;
    if ( !*((_DWORD *)dword_83A5F0 + a1) )
    {
      *((_DWORD *)dword_83A5F0 + a1) = 1;
      result = (_DWORD *)sub_57D340();
    }
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    return (_DWORD *)sub_55B3F0(a1, a2, a3, a4, a5);
  }
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 232  sub_545EC0 ====

void __stdcall sub_545EC0(int a1, _DWORD **a2)
{
  char v2; // bl
  _DWORD **v3; // esi
  _DWORD **v4; // eax
  _DWORD **v5; // eax
  _DWORD *v6; // edi
  int v7; // esi
  int v8; // esi
  _DWORD **v9; // eax
  _DWORD *v10; // eax
  _DWORD *v11; // eax
  _DWORD *v12; // eax
  _DWORD *v13; // edi
  int v14; // esi
  _DWORD **v15; // eax
  int v16[4]; // [esp+10h] [ebp-38h] BYREF
  void *v17[7]; // [esp+20h] [ebp-28h] BYREF
  int v18; // [esp+44h] [ebp-4h]

  v2 = (char)a2;
  if ( a1 >= 0 )
  {
    sub_40DFA0(v17);
    v18 = 0;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    sub_414400();
    v18 = -1;
    if ( v17[5] >= (void *)0x10 )
      operator delete(v17[0]);
    if ( byte_8295ED )
    {
      if ( *(_DWORD *)sub_4104B0(&a1) )
      {
        v10 = (_DWORD *)sub_4104B0(&a1);
        (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v10 + 48))(*v10);
      }
    }
    else if ( *(_DWORD *)sub_4104B0(&a1) )
    {
      v11 = (_DWORD *)sub_4104B0(&a1);
      if ( v2 )
        sub_4F4BD0();
      else
        (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v11 + 48))(*v11);
      v12 = (_DWORD *)sub_4104B0(&a1);
      v13 = v12;
      v14 = *v12;
      if ( *v12 )
      {
        v15 = (_DWORD **)v12[1];
        if ( v15 != *(_DWORD ***)(v14 + 380) )
        {
          *v15[1] = *v15;
          (*v15)[1] = v15[1];
          operator delete(v15);
          --*(_DWORD *)(v14 + 384);
        }
      }
      *v13 = 0;
    }
  }
  else
  {
    sub_414400();
    v3 = (_DWORD **)dword_83D4EC;
    if ( byte_8295ED )
    {
      v4 = *(_DWORD ***)dword_83D4EC;
      a2 = v4;
      if ( v4 != dword_83D4EC )
      {
        do
        {
          if ( v4[4] )
          {
            (*(void (__thiscall **)(_DWORD *))(*v4[4] + 48))(v4[4]);
            v3 = (_DWORD **)dword_83D4EC;
          }
          sub_4132D0();
          v4 = a2;
        }
        while ( a2 != v3 );
      }
    }
    else if ( v2 )
    {
      v6 = *(_DWORD **)dword_83D4EC;
      a2 = (_DWORD **)v6;
      if ( v6 != dword_83D4EC )
      {
        do
        {
          if ( v6[4] )
          {
            v7 = v6[4];
            if ( *(_DWORD *)(v7 + 444) || (*(unsigned __int8 (__thiscall **)(_DWORD))(*(_DWORD *)v7 + 84))(v6[4]) )
            {
              v16[0] = 57;
              sub_42F6F0((char *)(v7 + 428), (int)v16);
            }
            else
            {
              (*(void (__thiscall **)(int))(*(_DWORD *)v7 + 48))(v7);
            }
            v8 = v6[4];
            if ( v8 )
            {
              v9 = (_DWORD **)v6[5];
              if ( v9 != *(_DWORD ***)(v8 + 380) )
              {
                *v9[1] = *v9;
                (*v9)[1] = v9[1];
                operator delete(v9);
                --*(_DWORD *)(v8 + 384);
              }
            }
            v6[4] = 0;
            v3 = (_DWORD **)dword_83D4EC;
          }
          sub_4132D0();
          v6 = a2;
        }
        while ( a2 != v3 );
      }
    }
    else
    {
      v5 = *(_DWORD ***)dword_83D4EC;
      a2 = v5;
      if ( v5 != dword_83D4EC )
      {
        do
        {
          if ( v5[4] )
          {
            (*(void (__thiscall **)(_DWORD *))(*v5[4] + 48))(v5[4]);
            v3 = (_DWORD **)dword_83D4EC;
          }
          sub_4132D0();
          v5 = a2;
        }
        while ( a2 != v3 );
      }
    }
  }
}

// strings: 

//==== fn 383  sub_5114A0 ====

int __stdcall sub_5114A0(int a1, char a2)
{
  int result; // eax

  result = sub_414BC0();
  if ( !byte_8295ED )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    result = sub_559C90(a1);
    if ( a2 )
    {
      dword_829570 = -1;
      dword_829624 = 4096;
    }
  }
  return result;
}

// strings: 

//==== fn 181  sub_510390 ====

int __fastcall sub_510390(int a1, int a2, int a3, int a4, char a5)
{
  int v5; // eax
  int result; // eax

  if ( a1 == 1 )
    v5 = 1;
  else
    v5 = 3 * (unsigned __int16)a1 / 5;
  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_520B20(v5, a4);
  if ( !byte_8295ED && dword_829618 != 9 )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 2;
    }
  }
  return result;
}

// strings: 

//==== fn 243  sub_547C40 ====

int __userpurge sub_547C40@<eax>(int a1@<eax>, int a2, int a3, int a4, int a5, char a6, char a7)
{
  int v7; // ebx
  char v8; // di
  int result; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // edi
  _DWORD *v15; // eax
  int v16; // esi
  int v17; // esi

  v7 = a3;
  v8 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  if ( a1 <= 0 )
    a1 = 1;
  v11 = sub_40FE30(v8);
  if ( v7 )
  {
    result = sub_401740(&dword_7E8B28);
    *(_DWORD *)(result + 28) = 0;
  }
  else
  {
    a3 = v11 + 8;
    v12 = sub_401740(&dword_7E8B44);
    *(_DWORD *)(v12 + 28) = a4;
    v13 = sub_401740(&dword_7E8B28);
    *(_DWORD *)(v13 + 28) = a5;
    if ( a1 == 1 )
      v14 = 1;
    else
      v14 = 3 * (unsigned __int16)a1 / 5;
    result = sub_401740(&dword_7E8B60);
    *(_DWORD *)(result + 28) = v14;
  }
  if ( !byte_8295ED )
  {
    if ( a6 )
    {
      if ( v7 == 1 )
        v17 = 1;
      else
        v17 = 3 * (unsigned __int16)v7 / 5;
      sub_4104B0(&a2);
      result = sub_4F72C0(v17, a4, a5);
    }
    else
    {
      v15 = (_DWORD *)sub_4104B0(&a2);
      sub_4F81E0(*v15);
      if ( v7 == 1 )
        v16 = 1;
      else
        v16 = 3 * (unsigned __int16)v7 / 5;
      sub_4104B0(&a2);
      result = sub_4F65F0(v16, a4, a5, 0);
    }
    if ( a7 )
    {
      result = a2;
      dword_829624 = 512;
      dword_829548 = 8;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 395  sub_56F040 ====

void __stdcall sub_56F040(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8)
{
  int v8; // ebx
  int v9; // esi
  int v10; // eax
  int v11; // eax
  _DWORD *v12; // eax
  void *v13; // eax
  void *v14[5]; // [esp+Ch] [ebp-2Ch] BYREF
  unsigned int v15; // [esp+20h] [ebp-18h]
  void *v16; // [esp+28h] [ebp-10h]
  int v17; // [esp+34h] [ebp-4h]

  v8 = a1;
  if ( (_BYTE)a8 )
  {
    sub_40DFA0(v14);
    v17 = 0;
    sub_40FB50(&dword_7E65C0, &dword_83FEA0);
    sub_414400();
    v17 = -1;
    if ( v15 >= 0x10 )
      operator delete(v14[0]);
    v15 = 15;
    v14[4] = 0;
    LOBYTE(v14[0]) = 0;
  }
  else
  {
    if ( (unsigned __int8)sub_42CD70(a1) )
    {
      nullsub_1();
      return;
    }
    v9 = sub_42CCF0(v8);
    sub_40B1A0(&dword_7E49F8, v9 + 40);
    sub_401D30(a2, 0, -1);
    v10 = sub_401740(&dword_7E64A8);
    *(_DWORD *)(v10 + 28) = a4;
    v11 = sub_401740(&dword_7E4AF4);
    *(_DWORD *)(v11 + 28) = a7;
    *(_DWORD *)(sub_401740(&dword_7E65DC) + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( *(_DWORD *)sub_42CDF0(&a1) )
    {
      v12 = (_DWORD *)sub_42CDF0(&a1);
      (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v12 + 48))(*v12);
    }
    v13 = operator new(0x548u);
    v16 = v13;
    v17 = 1;
    if ( v13 )
      sub_54E480(v13, v8, a2, a3, a4, a5, a6, a7, 0, a8);
    v17 = -1;
    sub_413340();
    sub_42CDF0(&a1);
    sub_410CB0();
  }
}

// strings: sub_54E480: ogg | sub_54E480: wav | ??2@YAPAXI@Z: bad allocation | sub_413340: list<T> too long | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 396  sub_56ED30 ====

void __stdcall sub_56ED30(int a1, int a2, char a3)
{
  struct _EXCEPTION_REGISTRATION_RECORD *ExceptionList; // eax
  int v4; // ebx
  int v5; // esi
  void *v6; // edi
  _DWORD *v7; // esi
  int v8; // edi
  _DWORD **v9; // eax
  _DWORD *v10; // eax
  _DWORD *v11; // eax
  _DWORD *v12; // edi
  int v13; // esi
  _DWORD **v14; // eax
  void *v15[9]; // [esp+0h] [ebp-28h] BYREF
  int v16; // [esp+24h] [ebp-4h]

  v16 = -1;
  ExceptionList = NtCurrentTeb()->NtTib.ExceptionList;
  v15[8] = &loc_59C5F3;
  v15[7] = ExceptionList;
  v4 = a2;
  v5 = a1;
  if ( a1 >= 0 )
  {
    sub_40DFA0(v15);
    v16 = 0;
    sub_40FB50(&dword_7E65C0, &dword_83FEA0);
    sub_414400();
    v16 = -1;
    if ( v15[5] >= (void *)0x10 )
      operator delete(v15[0]);
  }
  else
  {
    sub_414400();
  }
  if ( !byte_8295ED )
  {
    if ( v5 >= 0 )
    {
      if ( *(_DWORD *)sub_42CDF0(&a1) )
      {
        v10 = (_DWORD *)sub_42CDF0(&a1);
        sub_54E040(*v10);
        v11 = (_DWORD *)sub_42CDF0(&a1);
        v12 = v11;
        v13 = *v11;
        if ( *v11 )
        {
          v14 = (_DWORD **)v11[1];
          if ( v14 != *(_DWORD ***)(v13 + 380) )
          {
            *v14[1] = *v14;
            (*v14)[1] = v14[1];
            operator delete(v14);
            --*(_DWORD *)(v13 + 384);
          }
        }
        *v12 = 0;
      }
      else
      {
        nullsub_1();
      }
    }
    else if ( v5 >= -1 )
    {
      v6 = dword_83D4CC;
      v7 = *(_DWORD **)dword_83D4CC;
      a1 = (int)v7;
      if ( v7 != dword_83D4CC )
      {
        do
        {
          if ( v7[4] )
          {
            sub_54E040(v7[4]);
            v8 = v7[4];
            if ( v8 )
            {
              v9 = (_DWORD **)v7[5];
              if ( v9 != *(_DWORD ***)(v8 + 380) )
              {
                *v9[1] = *v9;
                (*v9)[1] = v9[1];
                operator delete(v9);
                --*(_DWORD *)(v8 + 384);
              }
            }
            v7[4] = 0;
            v6 = dword_83D4CC;
          }
          sub_4132D0();
          v7 = (_DWORD *)a1;
        }
        while ( (void *)a1 != v6 );
      }
    }
    else
    {
      sub_54E190(v4);
    }
    if ( a3 )
      dword_829624 = 1024;
  }
}

// strings: 

//==== fn 284  sub_58C040 ====

int __stdcall sub_58C040(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, void *a9)
{
  int v9; // ebx
  int result; // eax
  int v11; // edi
  int v12; // eax
  int v13; // eax
  int v14; // eax
  int v15; // eax
  int v16; // eax
  int v17; // eax
  int v18; // eax
  void *v19; // esi
  int v20; // edi
  void *v21; // eax

  v9 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
    return nullsub_1();
  v11 = sub_40FF30(v9);
  v12 = sub_401740(&dword_7DD544);
  *(_DWORD *)(v12 + 28) = a5;
  v13 = sub_401740(&dword_7DD410);
  *(_DWORD *)(v13 + 28) = a3;
  v14 = sub_401740(&dword_7DD42C);
  *(_DWORD *)(v14 + 28) = a4;
  *(_DWORD *)(sub_401740(&dword_7DD8A8) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DD8C4) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE6FC) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE7A4) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7C0) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7DC) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7F8) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DD8E0) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DD8FC) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE814) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE830) + 28) = -999999;
  v15 = sub_401740(&dword_7DD560);
  *(_DWORD *)(v15 + 28) = a6;
  v16 = sub_401740(&dword_7DD57C);
  *(_DWORD *)(v16 + 28) = a7;
  v17 = sub_401740(&dword_7DD598);
  *(_DWORD *)(v17 + 28) = a8;
  v18 = sub_401740(&dword_7DD5B4);
  v19 = a9;
  *(_DWORD *)(v18 + 28) = a9;
  sub_40B1A0(&dword_7DD3D8, v11 + 40);
  v20 = a2;
  result = sub_401D30(a2, 0, -1);
  if ( !byte_8295ED )
  {
    v21 = operator new(0x27E0u);
    a9 = v21;
    if ( v21 )
      sub_4F11D0(v21, v9, v20, a3, a4, a5, a6, v19);
    sub_413340();
    sub_410590(&a1);
    return sub_410CB0();
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 397  sub_56EFE0 ====

int __userpurge sub_56EFE0@<eax>(int a1@<edi>, char a2, int a3)
{
  char v3; // si
  int result; // eax
  bool v5; // zf
  _DWORD *v6; // eax

  v3 = a2;
  if ( !(unsigned __int8)sub_42CD70(a2) )
    return nullsub_1();
  sub_42CCF0(v3);
  result = sub_401740(&dword_7E64A8);
  v5 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a1;
  if ( v5 )
  {
    v6 = (_DWORD *)sub_42CDF0(&a2);
    return sub_54DFB0(*v6, a1);
  }
  return result;
}

// strings: 

//==== fn 398  sub_56EF70 ====

int __userpurge sub_56EF70@<eax>(int a1@<edi>, char a2, int a3)
{
  char v3; // si
  int result; // eax
  bool v5; // zf
  _DWORD *v6; // eax

  v3 = a2;
  if ( !(unsigned __int8)sub_42CD70(a2) )
    return nullsub_1();
  sub_42CCF0(v3);
  result = sub_401740(&dword_7E64C4);
  v5 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a1;
  if ( !v5 )
    return result;
  if ( !*(_DWORD *)sub_42CDF0(&a2) )
    return nullsub_1();
  v6 = (_DWORD *)sub_42CDF0(&a2);
  return sub_54DF20(*v6, a1);
}

// strings: 

//==== fn 318  sub_588C80 ====

int __userpurge sub_588C80@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // si
  int result; // eax
  int v10; // eax
  bool v11; // zf
  _DWORD *v12; // eax
  int v13; // esi
  _DWORD *v14; // eax
  int v15; // esi
  _DWORD v16[7]; // [esp+10h] [ebp-1Ch]

  v6 = a3;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v7);
  v16[0] = 0;
  v16[1] = 16;
  v16[2] = 32;
  v16[3] = 128;
  v16[4] = 256;
  v16[5] = 512;
  v16[6] = 0x100000;
  a3 = v16[a4];
  v10 = sub_401740(&dword_7DD81C);
  *(_DWORD *)(v10 + 28) = a3;
  result = sub_401740(&dword_7DD838);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = (a1 << 8) / 100;
  if ( v11 )
  {
    if ( a5 )
    {
      if ( v6 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)v6 / 5;
      sub_410590(&a2);
      result = sub_4F6190(v15, v6 & 0xFFFF0000, a3);
    }
    else
    {
      v12 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v12);
      if ( v6 == 1 )
        v13 = 1;
      else
        v13 = 3 * (unsigned __int16)v6 / 5;
      v14 = (_DWORD *)sub_410590(&a2);
      result = sub_4F56C0(*v14, v13, a3);
    }
    if ( a6 )
    {
      dword_829624 = 0x80000;
      dword_829540 = 16;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 359  sub_58C4F0 ====

int __stdcall sub_58C4F0(int a1)
{
  int v1; // esi
  int v3; // esi
  _DWORD *v4; // eax
  _DWORD v5[4]; // [esp+4h] [ebp-10h] BYREF

  v1 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
      v5[3] = -1;
    }
    v5[0] = v1;
    if ( byte_8295ED && !*(_DWORD *)sub_410590(v5) && (unsigned __int8)sub_40FFB0(v1) )
      sub_553A40(v1);
    v3 = *(_DWORD *)(*(_DWORD *)sub_410590(&a1) + 312);
    if ( byte_8295ED )
    {
      v4 = (_DWORD *)sub_410590(&a1);
      (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v4 + 48))(*v4);
    }
    return v3;
  }
  else
  {
    nullsub_1();
    return 0;
  }
}

// strings: 

//==== fn 360  sub_58C400 ====

int __stdcall sub_58C400(int a1)
{
  int v1; // esi
  int v3; // esi
  _DWORD *v4; // eax
  _DWORD v5[4]; // [esp+4h] [ebp-10h] BYREF

  v1 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
      v5[3] = -1;
    }
    v5[0] = v1;
    if ( byte_8295ED && !*(_DWORD *)sub_410590(v5) && (unsigned __int8)sub_40FFB0(v1) )
      sub_553A40(v1);
    v3 = *(_DWORD *)(*(_DWORD *)sub_410590(&a1) + 316);
    if ( byte_8295ED )
    {
      v4 = (_DWORD *)sub_410590(&a1);
      (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v4 + 48))(*v4);
    }
    return v3;
  }
  else
  {
    nullsub_1();
    return 0;
  }
}

// strings: 

//==== fn 384  sub_511650 ====

int __userpurge sub_511650@<eax>(int a1@<esi>, int a2)
{
  int result; // eax
  bool v3; // zf

  result = sub_401740(&dword_7C8B9C);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a1;
  if ( v3 )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    result = dword_83D470;
    if ( dword_83D470 )
      return sub_550480(dword_83D470, a1);
  }
  return result;
}

// strings: 

//==== fn 387  sub_5115C0 ====

int __userpurge sub_5115C0@<eax>(int a1@<esi>, int a2)
{
  int result; // eax
  bool v3; // zf

  result = sub_401740(&dword_7C8BB8);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a1;
  if ( v3 )
  {
    result = dword_83D470;
    if ( dword_83D470 )
      return sub_550390(dword_83D470, a1);
  }
  return result;
}

// strings: 

//==== fn 382  sub_5117F0 ====

_DWORD *__stdcall sub_5117F0(void *a1, int a2, int a3, int a4, int a5, int a6, int a7)
{
  _DWORD *result; // eax
  _BYTE v8[12]; // [esp+14h] [ebp-18h] BYREF
  int v9; // [esp+28h] [ebp-4h]

  if ( !*(_DWORD *)(sub_40F680(v8) + 4)
    || *(void **)(sub_401740(&dword_7C8B80) + 28) != a1
    || (result = (_DWORD *)sub_401740(&dword_7C8B9C), !result[7]) )
  {
    if ( *((int *)dword_83BD18 + 16 * (_DWORD)a1 + 14) < 0 )
    {
      sub_414BC0();
    }
    else
    {
      *(_DWORD *)(sub_401740(&dword_7C8B80) + 28) = a1;
      *(_DWORD *)(sub_401740(&dword_7C8B9C) + 28) = a3;
      *(_DWORD *)(sub_401740(&dword_7C8BB8) + 28) = a5;
      *(_DWORD *)(sub_401740(&dword_7C8BD4) + 28) = a6;
      *(_DWORD *)(sub_401740(&dword_7C8BF0) + 28) = 0;
      *(_DWORD *)(sub_401740(&dword_7C8C0C) + 28) = 0;
    }
    result = dword_83A610;
    if ( !*((_DWORD *)dword_83A610 + (_DWORD)a1) )
    {
      *((_DWORD *)dword_83A610 + (_DWORD)a1) = 1;
      result = (_DWORD *)sub_57D340();
    }
    if ( !byte_8295ED )
    {
      dword_829570 = 0;
      if ( (dword_829478 & 1) == 0 )
      {
        dword_829478 |= 1u;
        v9 = 0;
        sub_559FB0();
        atexit(sub_636A00);
        v9 = -1;
      }
      return (_DWORD *)sub_559D20(a1, a2, a3, a4, a5, a6, a7);
    }
  }
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 306  sub_589F10 ====

int __userpurge sub_589F10@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // si
  int result; // eax
  int v10; // edi
  int v11; // ebx
  bool v12; // zf
  _DWORD *v13; // eax
  _DWORD *v14; // eax
  int v15; // esi

  v6 = a4;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v7);
  v10 = (a1 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7DD988) + 28) = v10;
  v11 = (v6 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7DD9A4) + 28) = v11;
  *(_DWORD *)(sub_401740(&dword_7DD9C0) + 28) = 0;
  result = sub_401740(&dword_7DD9DC);
  v12 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v12 )
  {
    if ( a5 )
    {
      if ( a3 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      result = sub_4F7340(v15, a3 & 0xFFFF0000, v10);
    }
    else
    {
      v13 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v13);
      v14 = (_DWORD *)sub_410590(&a2);
      result = sub_4F66D0(*v14, a3 & 0xFFFF0000, v11);
    }
    if ( a6 )
    {
      dword_829624 = 0x80000;
      dword_829540 = 8;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 277  sub_5465E0 ====

int __stdcall sub_5465E0(int a1)
{
  int v1; // esi
  int v2; // eax
  void *v4[5]; // [esp+4h] [ebp-28h] BYREF
  unsigned int v5; // [esp+18h] [ebp-14h]
  int v6; // [esp+28h] [ebp-4h]

  v1 = sub_40DFA0(v4);
  v6 = 0;
  v2 = sub_40FB50(&dword_7BF7CC, &dword_83FEA0);
  sub_40FB50(v1, v2 + 132);
  v6 = -1;
  if ( v5 >= 0x10 )
    operator delete(v4[0]);
  v5 = 15;
  v4[4] = 0;
  LOBYTE(v4[0]) = 0;
  return *(_DWORD *)(sub_401740(&dword_7E8540) + 28);
}

// strings: 

//==== fn 278  sub_546540 ====

int __stdcall sub_546540(int a1)
{
  int v1; // esi
  int v2; // eax
  void *v4[5]; // [esp+4h] [ebp-28h] BYREF
  unsigned int v5; // [esp+18h] [ebp-14h]
  int v6; // [esp+28h] [ebp-4h]

  v1 = sub_40DFA0(v4);
  v6 = 0;
  v2 = sub_40FB50(&dword_7BF7CC, &dword_83FEA0);
  sub_40FB50(v1, v2 + 132);
  v6 = -1;
  if ( v5 >= 0x10 )
    operator delete(v4[0]);
  v5 = 15;
  v4[4] = 0;
  LOBYTE(v4[0]) = 0;
  return *(_DWORD *)(sub_401740(&dword_7E855C) + 28);
}

// strings: 

//==== fn 301  sub_58A620 ====

int __userpurge sub_58A620@<eax>(int a1@<eax>, int a2@<ecx>, int a3, int a4, char a5, char a6)
{
  char v6; // bl
  int result; // eax
  int v10; // esi
  int v11; // edi
  bool v12; // zf
  _DWORD *v13; // eax
  int v14; // ebx
  _DWORD *v15; // eax
  int v16; // ebx

  v6 = a3;
  if ( !(unsigned __int8)sub_40FFB0(a3) )
    return nullsub_1();
  sub_40FF30(v6);
  v10 = (a2 << 8) / 100;
  *(_DWORD *)(sub_401740(&dword_7DD8A8) + 28) = v10;
  v11 = (a1 << 8) / 100;
  result = sub_401740(&dword_7DD8C4);
  v12 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v11;
  if ( v12 )
  {
    if ( a5 )
    {
      if ( a4 == 1 )
        v16 = 1;
      else
        v16 = 3 * (unsigned __int16)a4 / 5;
      sub_410590(&a3);
      result = sub_4F6560(v16, a4 & 0xFFFF0000, v10);
    }
    else
    {
      v13 = (_DWORD *)sub_410590(&a3);
      sub_4F81E0(*v13);
      if ( a4 == 1 )
        v14 = 1;
      else
        v14 = 3 * (unsigned __int16)a4 / 5;
      v15 = (_DWORD *)sub_410590(&a3);
      result = sub_4F5E80(*v15, v14, v11);
    }
    if ( a6 )
    {
      result = a3;
      dword_829624 = 0x80000;
      dword_829540 = 5;
      dword_82953C = a3;
    }
  }
  return result;
}

// strings: 

//==== fn 229  sub_548FE0 ====

void __stdcall sub_548FE0(int a1, int a2, int a3, char a4)
{
  int v4; // edi
  int v5; // esi
  int *v6; // eax
  int v7; // ecx
  int v8; // eax
  _BYTE *v9; // ecx
  int *v10; // eax
  int v11; // ecx
  int v12; // eax
  _DWORD *v13; // eax
  int v14; // eax
  int v15; // ebx
  int v16; // esi
  int v17; // ecx
  int v18; // edi
  int v19; // esi
  int v20; // ecx
  int v21; // eax
  int v22; // [esp-4h] [ebp-17Ch]
  int v23; // [esp-4h] [ebp-17Ch]
  _BYTE v24[136]; // [esp+10h] [ebp-168h] BYREF
  _BYTE v25[4]; // [esp+98h] [ebp-E0h] BYREF
  int v26; // [esp+9Ch] [ebp-DCh]
  int v27; // [esp+120h] [ebp-58h] BYREF
  int v28; // [esp+128h] [ebp-50h] BYREF
  void *v29[5]; // [esp+130h] [ebp-48h] BYREF
  unsigned int v30; // [esp+144h] [ebp-34h]
  void *v31[5]; // [esp+14Ch] [ebp-2Ch] BYREF
  unsigned int v32; // [esp+160h] [ebp-18h]
  bool v33; // [esp+16Bh] [ebp-Dh]
  int v34; // [esp+174h] [ebp-4h]

  v4 = a1;
  if ( (unsigned __int8)sub_40FEB0(a1) )
  {
    sub_40F7E0();
    v34 = 0;
    v5 = sub_40FE30(v4);
    v26 = *(_DWORD *)(v5 + 4);
    sub_4146C0(v5 + 8);
    sub_414840(v5 + 40);
    sub_4148E0(v5 + 72);
    sub_414980(v5 + 104);
    sub_40DFA0(v31);
    LOBYTE(v34) = 1;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    sub_414400();
    LOBYTE(v34) = 0;
    if ( v32 >= 0x10 )
      operator delete(v31[0]);
    sub_40DFA0(v31);
    LOBYTE(v34) = 2;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    v6 = (int *)sub_40F680(&v27);
    v7 = *v6;
    v33 = v6[1] != 0;
    LOBYTE(v34) = 0;
    v28 = v7;
    if ( v32 >= 0x10 )
      operator delete(v31[0]);
    if ( v33 )
    {
      v8 = sub_40FE30(a2);
      sub_404510(v8);
      LOBYTE(v34) = 3;
      sub_40DFA0(v31);
      LOBYTE(v34) = 4;
      sub_40FB50(&dword_7EA124, &dword_83FEA0);
      sub_414400();
      LOBYTE(v34) = 3;
      if ( v32 >= 0x10 )
        operator delete(v31[0]);
      sub_40DFA0(v31);
      LOBYTE(v34) = 5;
      sub_40FB50(&dword_7EA124, &dword_83FEA0);
      sub_42D0A0(v25);
      LOBYTE(v34) = 3;
      if ( v32 >= 0x10 )
        operator delete(v31[0]);
      sub_40DFA0(v31);
      LOBYTE(v34) = 6;
      sub_40FB50(&dword_7EA124, &dword_83FEA0);
      sub_42D0A0(v24);
      if ( v32 >= 0x10 )
        operator delete(v31[0]);
      LOBYTE(v34) = 0;
      sub_404900(v24);
      v9 = v25;
    }
    else
    {
      sub_40DFA0(v31);
      LOBYTE(v34) = 7;
      sub_40FB50(&dword_7EA124, &dword_83FEA0);
      sub_42D0A0(v25);
      if ( v32 >= 0x10 )
        operator delete(v31[0]);
      v9 = v25;
    }
LABEL_23:
    v34 = -1;
    sub_404900(v9);
    v4 = a1;
    goto LABEL_24;
  }
  sub_40DFA0(v29);
  v34 = 8;
  sub_40FB50(&dword_7EA124, &dword_83FEA0);
  v10 = (int *)sub_40F680(&v28);
  v11 = *v10;
  v33 = v10[1] != 0;
  v34 = -1;
  v27 = v11;
  if ( v30 >= 0x10 )
    operator delete(v29[0]);
  if ( v33 )
  {
    v12 = sub_40FE30(a2);
    sub_404510(v12);
    v34 = 9;
    sub_40DFA0(v29);
    LOBYTE(v34) = 10;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    sub_42D0A0(v24);
    if ( v30 >= 0x10 )
      operator delete(v29[0]);
    v9 = v24;
    goto LABEL_23;
  }
LABEL_24:
  if ( *((_BYTE *)dword_83BD98 + 12 * v4 + 8) )
  {
    sub_40DFA0(v29);
    v34 = 11;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    sub_414400();
    v34 = -1;
    if ( v30 >= 0x10 )
      operator delete(v29[0]);
  }
  if ( *((_BYTE *)dword_83BD98 + 12 * a2 + 8) )
  {
    sub_40DFA0(v31);
    v34 = 12;
    sub_40FB50(&dword_7EA124, &dword_83FEA0);
    sub_414400();
    v34 = -1;
    if ( v32 >= 0x10 )
      operator delete(v31[0]);
    v32 = 15;
    v31[4] = 0;
    LOBYTE(v31[0]) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( *(_DWORD *)sub_4104B0(&a1) )
    {
      v13 = (_DWORD *)sub_4104B0(&a1);
      sub_4F81E0(*v13);
    }
    if ( *(_DWORD *)sub_4104B0(&a1) )
    {
      if ( (dword_829478 & 1) == 0 )
      {
        dword_829478 |= 1u;
        v34 = 13;
        sub_559FB0();
        atexit(sub_636A00);
        v34 = -1;
      }
      if ( (unsigned __int8)sub_550FF0() )
      {
        sub_4104B0(&a1);
        sub_54C4D0(0);
        if ( (unsigned __int8)sub_40FEB0(a2) )
        {
          if ( *(_DWORD *)sub_4104B0(&a2) )
          {
            sub_4104B0(&a2);
            sub_54C4D0(0);
          }
        }
        v22 = sub_4104B0(&a1);
        v14 = sub_4104B0(&a2);
        sub_42CF80(v14, v22);
      }
      else
      {
        if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
        {
          v15 = a3;
          if ( a3 == 1 )
            v16 = 1;
          else
            v16 = 3 * (unsigned __int16)a3 / 5;
        }
        else
        {
          if ( a3 == 1 )
            v17 = 1;
          else
            v17 = 3 * (unsigned __int16)a3 / 5;
          v15 = a3;
          v16 = v17 * (32 - dword_82A13C) / 16;
        }
        sub_4104B0(&a1);
        v18 = a2;
        sub_54C4D0(v16);
        if ( (unsigned __int8)sub_40FEB0(v18) && *(_DWORD *)sub_4104B0(&a2) )
        {
          if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
          {
            if ( v15 == 1 )
              v19 = 1;
            else
              v19 = 3 * (unsigned __int16)v15 / 5;
          }
          else
          {
            if ( v15 == 1 )
              v20 = 1;
            else
              v20 = 3 * (unsigned __int16)v15 / 5;
            v19 = v20 * (32 - dword_82A13C) / 16;
          }
          sub_4104B0(&a2);
          sub_54C4D0(v19);
        }
        v23 = sub_4104B0(&a1);
        v21 = sub_4104B0(&a2);
        sub_42CF80(v21, v23);
        if ( !a4 )
        {
          dword_829624 = 512;
          dword_829548 = 1;
          dword_829544 = v18;
        }
      }
    }
    else
    {
      nullsub_1();
    }
  }
}

// strings: sub_42CF80: list<T> too long

//==== fn 228  sub_546150 ====

_DWORD *__stdcall sub_546150(_DWORD *a1, int a2, int a3, char a4)
{
  int v4; // ebx
  _DWORD *v5; // esi
  _DWORD *result; // eax
  _DWORD *v7; // edi
  int v8; // eax
  int v9; // ecx
  int v10; // esi
  _DWORD **v11; // eax
  int v12; // esi
  int v13; // ecx
  _DWORD *v14; // eax
  void *v15[5]; // [esp+10h] [ebp-28h] BYREF
  unsigned int v16; // [esp+24h] [ebp-14h]
  int v17; // [esp+34h] [ebp-4h]

  v4 = a3;
  if ( (int)a1 < 0 )
  {
    sub_414400();
    if ( byte_8295ED )
    {
      v5 = dword_83D4EC;
      result = *(_DWORD **)dword_83D4EC;
      a1 = result;
      if ( result != dword_83D4EC )
      {
        do
        {
          if ( result[4] )
          {
            (*(void (__thiscall **)(_DWORD))(*(_DWORD *)result[4] + 48))(result[4]);
            v5 = dword_83D4EC;
          }
          sub_4132D0();
          result = a1;
        }
        while ( a1 != v5 );
      }
    }
    else
    {
      result = *(_DWORD **)dword_83D4EC;
      v7 = result;
      a1 = *(_DWORD **)dword_83D4EC;
      if ( result != dword_83D4EC )
      {
        do
        {
          if ( v7[4] )
          {
            if ( (dword_829478 & 1) == 0 )
            {
              dword_829478 |= 1u;
              sub_559FB0();
              atexit(sub_636A00);
              v17 = -1;
            }
            if ( (unsigned __int8)sub_550FF0() || dword_83D490 )
            {
              (*(void (__thiscall **)(_DWORD))(*(_DWORD *)v7[4] + 48))(v7[4]);
            }
            else
            {
              if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
              {
                if ( v4 == 1 )
                  v8 = 1;
                else
                  v8 = 3 * (unsigned __int16)v4 / 5;
              }
              else
              {
                if ( v4 == 1 )
                  v9 = 1;
                else
                  v9 = 3 * (unsigned __int16)v4 / 5;
                v8 = v9 * (32 - dword_82A13C) / 16;
              }
              sub_54C580(a2, v8);
              if ( a4 )
              {
                v10 = v7[4];
                if ( v10 )
                {
                  v11 = (_DWORD **)v7[5];
                  if ( v11 != *(_DWORD ***)(v10 + 380) )
                  {
                    *v11[1] = *v11;
                    (*v11)[1] = v11[1];
                    operator delete(v11);
                    --*(_DWORD *)(v10 + 384);
                  }
                }
                v7[4] = 0;
              }
              else
              {
                dword_829624 = 512;
                dword_829548 = 15;
                dword_829544 = -1;
              }
            }
          }
          result = (_DWORD *)sub_4132D0();
          v7 = a1;
        }
        while ( a1 != dword_83D4EC );
      }
    }
    return result;
  }
  sub_40DFA0(v15);
  v12 = 1;
  v17 = 1;
  sub_40FB50(&dword_7EA124, &dword_83FEA0);
  sub_414400();
  v17 = -1;
  if ( v16 >= 0x10 )
    operator delete(v15[0]);
  v16 = 15;
  v15[4] = 0;
  LOBYTE(v15[0]) = 0;
  if ( byte_8295ED )
  {
    result = (_DWORD *)sub_4104B0(&a1);
    if ( !*result )
      return result;
LABEL_49:
    v14 = (_DWORD *)sub_4104B0(&a1);
    return (_DWORD *)(*(int (__thiscall **)(_DWORD))(*(_DWORD *)*v14 + 48))(*v14);
  }
  result = (_DWORD *)sub_4104B0(&a1);
  if ( !*result )
    return result;
  sub_4085B0();
  if ( (unsigned __int8)sub_550FF0() || dword_83D490 )
    goto LABEL_49;
  if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
  {
    if ( v4 != 1 )
      v12 = 3 * (unsigned __int16)v4 / 5;
  }
  else
  {
    if ( v4 == 1 )
      v13 = 1;
    else
      v13 = 3 * (unsigned __int16)v4 / 5;
    v12 = v13 * (32 - dword_82A13C) / 16;
  }
  sub_4104B0(&a1);
  result = (_DWORD *)sub_54C580(a2, v12);
  if ( a4 )
  {
    sub_4104B0(&a1);
    return (_DWORD *)sub_410CB0();
  }
  else
  {
    dword_829624 = 512;
    dword_829548 = 15;
    dword_829544 = (int)a1;
  }
  return result;
}

// strings: 

//==== fn 329  sub_587D70 ====

void __stdcall sub_587D70(int a1, char a2)
{
  char *v2; // [esp-8h] [ebp-38h]
  int v3[11]; // [esp+4h] [ebp-2Ch] BYREF

  if ( a2 )
  {
    if ( *(_DWORD *)sub_410590(&a1) )
    {
      v2 = (char *)(*(_DWORD *)sub_410590(&a1) + 428);
      v3[0] = 31;
      sub_42F6F0(v2, (int)v3);
    }
    else
    {
      nullsub_1();
    }
  }
  else
  {
    dword_829624 = 0x80000;
    dword_829540 = 0;
    dword_82953C = a1;
  }
}

// strings: 

//==== fn 98  sub_50D1A0 ====

int __userpurge sub_50D1A0@<eax>(int a1@<esi>, void *a2)
{
  const CHAR *v2; // ecx
  const CHAR *v3; // eax
  int result; // eax
  void *v5; // eax

  if ( (_BYTE)a2 )
  {
    if ( !*(_BYTE *)(dword_83D468 + 417) )
      ShowCursor(1);
    v2 = lpBuffer;
    if ( (unsigned int)dword_83A6CC < 0x10 )
      v2 = (const CHAR *)&lpBuffer;
    if ( *(_DWORD *)(a1 + 20) < 0x10u )
      v3 = (const CHAR *)a1;
    else
      v3 = *(const CHAR **)a1;
    result = MessageBoxA(hWndParent, v3, v2, 0);
    if ( !*(_BYTE *)(dword_83D468 + 417) )
      return ShowCursor(0);
  }
  else
  {
    v5 = operator new(0x1A8u);
    if ( v5 )
      sub_503090(v5, a1);
    sub_413340();
    result = sub_4089E0();
    dword_829624 = 0x20000;
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation

//==== fn 295  sub_58AF30 ====

int __stdcall sub_58AF30(int a1, void *a2, int a3, int a4, int a5)
{
  int v5; // ebx
  int result; // eax
  int v7; // edi
  int v8; // eax
  int v9; // eax
  int v10; // eax
  void *v11; // esi
  void *v12; // eax

  v5 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
    return nullsub_1();
  v7 = sub_40FF30(v5);
  v8 = sub_401740(&dword_7DD544);
  *(_DWORD *)(v8 + 28) = a5;
  v9 = sub_401740(&dword_7DD410);
  *(_DWORD *)(v9 + 28) = a3;
  v10 = sub_401740(&dword_7DD42C);
  *(_DWORD *)(v10 + 28) = a4;
  *(_DWORD *)(sub_401740(&dword_7DD8A8) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DD8C4) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE6FC) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE7A4) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7C0) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7DC) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7F8) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DD8E0) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DD8FC) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE814) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE830) + 28) = -999999;
  sub_40B1A0(&dword_7DD3D8, v7 + 40);
  v11 = a2;
  result = sub_401D30(a2, 0, -1);
  if ( !byte_8295ED )
  {
    v12 = operator new(0x27E0u);
    a2 = v12;
    if ( v12 )
      sub_4F11D0(v12, v5, v11, a3, a4, a5, 0, 0);
    sub_413340();
    sub_410590(&a1);
    return sub_410CB0();
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 254  sub_545E50 ====

int __stdcall sub_545E50(int a1, char a2)
{
  int result; // eax
  char *v3; // [esp-8h] [ebp-38h]
  int v4[11]; // [esp+4h] [ebp-2Ch] BYREF

  if ( a2 )
  {
    if ( *(_DWORD *)sub_4104B0(&a1) )
    {
      v3 = (char *)(*(_DWORD *)sub_4104B0(&a1) + 428);
      v4[0] = 31;
      return sub_42F6F0(v3, (int)v4);
    }
    else
    {
      return nullsub_1();
    }
  }
  else
  {
    result = a1;
    dword_829624 = 512;
    dword_829548 = 0;
    dword_829544 = a1;
  }
  return result;
}

// strings: 

//==== fn 353  sub_588400 ====

int __usercall sub_588400@<eax>(char a1@<sil>)
{
  if ( (unsigned __int8)sub_40FFB0(a1) )
  {
    sub_40FF30(a1);
    return *(_DWORD *)(sub_401740(&dword_7DD410) + 28);
  }
  else
  {
    nullsub_1();
    return 0;
  }
}

// strings: 

//==== fn 354  sub_5883C0 ====

int __usercall sub_5883C0@<eax>(char a1@<sil>)
{
  if ( (unsigned __int8)sub_40FFB0(a1) )
  {
    sub_40FF30(a1);
    return *(_DWORD *)(sub_401740(&dword_7DD42C) + 28);
  }
  else
  {
    nullsub_1();
    return 0;
  }
}

// strings: 

//==== fn 177  sub_510FA0 ====

int __userpurge sub_510FA0@<eax>(int a1@<eax>, int a2, char a3)
{
  int v4; // ebx
  int result; // eax
  bool v6; // zf
  int v7; // eax
  int v8; // eax
  int v9; // eax
  int v10; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // eax
  _BYTE v15[8]; // [esp+18h] [ebp-8h] BYREF

  if ( *(_DWORD *)(sub_40F680(v15) + 4) )
    *(_DWORD *)(sub_401740(&dword_7CDF48) + 28) = 0;
  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  v4 = (a2 << 8) / 100;
  *(_DWORD *)(sub_401740(&dword_7B565C) + 28) = 1;
  *(_DWORD *)(sub_401740(&dword_7B5678) + 28) = v4;
  *(_DWORD *)(sub_401740(&dword_7B5694) + 28) = 0;
  result = sub_401740(&dword_7B56B0);
  v6 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v6 )
  {
    if ( dword_83D488 )
    {
      *(_BYTE *)(dword_83D488 + 10204) = 1;
      if ( dword_83D488 )
        byte_8295F3 = 0;
    }
    if ( dword_8295C4 != 1 )
    {
      dword_8295C4 = 1;
      dword_83D918 = 1;
      dword_83D924 = 0;
      dword_83D928 = 256;
      dword_83D91C = 1;
      dword_83D914 = 0;
    }
    if ( (a1 & 0x10000) != 0 )
    {
      v7 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      sub_40B550(v7, v4);
      v8 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
      sub_40B550(v8, 0);
      v9 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
      result = sub_40B550(v9, 0);
    }
    else
    {
      v10 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      if ( (a1 & 0x20000) != 0 )
      {
        sub_40B4F0(v10, v4);
        v11 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_40B4F0(v11, 0);
        v12 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_40B4F0(v12, 0);
      }
      else
      {
        sub_407660(v10, v4);
        v13 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_407660(v13, 0);
        v14 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_407660(v14, 0);
      }
    }
    if ( !byte_8295ED )
    {
      if ( a3 )
      {
        dword_829624 = 128;
        dword_829550 = 1;
      }
    }
  }
  return result;
}

// strings: 

//==== fn 178  sub_510C00 ====

int __userpurge sub_510C00@<eax>(int a1@<eax>, int a2, char a3)
{
  int v4; // ebx
  int result; // eax
  bool v6; // zf
  int v7; // eax
  int v8; // eax
  int v9; // eax
  int v10; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // eax
  _BYTE v15[8]; // [esp+18h] [ebp-8h] BYREF

  if ( *(_DWORD *)(sub_40F680(v15) + 4) )
    *(_DWORD *)(sub_401740(&dword_7CDF48) + 28) = 0;
  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  v4 = (a2 << 8) / 100;
  *(_DWORD *)(sub_401740(&dword_7B565C) + 28) = 2;
  *(_DWORD *)(sub_401740(&dword_7B5678) + 28) = v4;
  *(_DWORD *)(sub_401740(&dword_7B5694) + 28) = 0;
  result = sub_401740(&dword_7B56B0);
  v6 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v6 )
  {
    if ( dword_83D488 )
    {
      *(_BYTE *)(dword_83D488 + 10204) = 1;
      if ( dword_83D488 )
        byte_8295F3 = 0;
    }
    if ( dword_8295C4 != 2 )
    {
      dword_8295C4 = 2;
      dword_83D918 = 1;
      dword_83D924 = 0;
      dword_83D928 = 0;
      dword_83D91C = 1;
      dword_83D914 = 0;
    }
    if ( (a1 & 0x10000) != 0 )
    {
      v7 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      sub_40B550(v7, v4);
      v8 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
      sub_40B550(v8, 0);
      v9 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
      result = sub_40B550(v9, 0);
    }
    else
    {
      v10 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      if ( (a1 & 0x20000) != 0 )
      {
        sub_40B4F0(v10, v4);
        v11 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_40B4F0(v11, 0);
        v12 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_40B4F0(v12, 0);
      }
      else
      {
        sub_407660(v10, v4);
        v13 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_407660(v13, 0);
        v14 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_407660(v14, 0);
      }
    }
    if ( !byte_8295ED )
    {
      if ( a3 )
      {
        dword_829624 = 128;
        dword_829550 = 1;
      }
    }
  }
  return result;
}

// strings: 

//==== fn 179  sub_510820 ====

int __userpurge sub_510820@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5)
{
  int result; // eax
  bool v7; // zf
  int v8; // eax
  int v9; // eax
  int v10; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // eax
  int v15; // eax
  _BYTE v16[8]; // [esp+18h] [ebp-8h] BYREF

  if ( *(_DWORD *)(sub_40F680(v16) + 4) )
    *(_DWORD *)(sub_401740(&dword_7CDF48) + 28) = 0;
  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  *(_DWORD *)(sub_401740(&dword_7B565C) + 28) = 9;
  *(_DWORD *)(sub_401740(&dword_7B5678) + 28) = a2;
  *(_DWORD *)(sub_401740(&dword_7B5694) + 28) = a3;
  result = sub_401740(&dword_7B56B0);
  v7 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a4;
  if ( v7 )
  {
    if ( dword_83D488 )
    {
      *(_BYTE *)(dword_83D488 + 10204) = 1;
      if ( dword_83D488 )
        byte_8295F3 = 0;
    }
    if ( dword_8295C4 != 9 )
    {
      dword_8295C4 = 9;
      dword_83D918 = 1;
      dword_83D924 = 0;
      dword_83D928 = 255;
      dword_83D91C = 1;
      dword_83D914 = 0;
      dword_83DA00 = 1;
      dword_83DA0C = 0;
      dword_83DA10 = 255;
      dword_83DA04 = 1;
      dword_83D9FC = 0;
      dword_83DAE8 = 1;
      dword_83DAF4 = 0;
      dword_83DAF8 = 255;
      dword_83DAEC = 1;
      dword_83DAE4 = 0;
    }
    if ( (a1 & 0x10000) != 0 )
    {
      v8 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      sub_40B550(v8, a2);
      v9 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
      sub_40B550(v9, a3);
      v10 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
      result = sub_40B550(v10, a4);
    }
    else
    {
      v11 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      if ( (a1 & 0x20000) != 0 )
      {
        sub_40B4F0(v11, a2);
        v12 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_40B4F0(v12, a3);
        v13 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_40B4F0(v13, a4);
      }
      else
      {
        sub_407660(v11, a2);
        v14 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_407660(v14, a3);
        v15 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_407660(v15, a4);
      }
    }
    if ( !byte_8295ED )
    {
      if ( a5 )
      {
        dword_829624 = 128;
        dword_829550 = 1;
      }
    }
  }
  return result;
}

// strings: 

//==== fn 180  sub_510440 ====

int __userpurge sub_510440@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5)
{
  int result; // eax
  bool v7; // zf
  int v8; // eax
  int v9; // eax
  int v10; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // eax
  int v15; // eax
  _BYTE v16[8]; // [esp+18h] [ebp-8h] BYREF

  if ( *(_DWORD *)(sub_40F680(v16) + 4) )
    *(_DWORD *)(sub_401740(&dword_7CDF48) + 28) = 0;
  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  *(_DWORD *)(sub_401740(&dword_7B565C) + 28) = 10;
  *(_DWORD *)(sub_401740(&dword_7B5678) + 28) = a2;
  *(_DWORD *)(sub_401740(&dword_7B5694) + 28) = a3;
  result = sub_401740(&dword_7B56B0);
  v7 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a4;
  if ( v7 )
  {
    if ( dword_83D488 )
    {
      *(_BYTE *)(dword_83D488 + 10204) = 1;
      if ( dword_83D488 )
        byte_8295F3 = 0;
    }
    if ( dword_8295C4 != 10 )
    {
      dword_8295C4 = 10;
      dword_83D918 = 1;
      dword_83D924 = 0;
      dword_83D928 = 0;
      dword_83D91C = 1;
      dword_83D914 = 0;
      dword_83DA00 = 1;
      dword_83DA0C = 0;
      dword_83DA10 = 0;
      dword_83DA04 = 1;
      dword_83D9FC = 0;
      dword_83DAE8 = 1;
      dword_83DAF4 = 0;
      dword_83DAF8 = 0;
      dword_83DAEC = 1;
      dword_83DAE4 = 0;
    }
    if ( (a1 & 0x10000) != 0 )
    {
      v8 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      sub_40B550(v8, a2);
      v9 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
      sub_40B550(v9, a3);
      v10 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
      result = sub_40B550(v10, a4);
    }
    else
    {
      v11 = (*(int (__thiscall **)(int *))(dword_83D910 + 12))(&dword_83D910);
      if ( (a1 & 0x20000) != 0 )
      {
        sub_40B4F0(v11, a2);
        v12 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_40B4F0(v12, a3);
        v13 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_40B4F0(v13, a4);
      }
      else
      {
        sub_407660(v11, a2);
        v14 = (*(int (__thiscall **)(int *))(dword_83D9F8 + 12))(&dword_83D9F8);
        sub_407660(v14, a3);
        v15 = (*(int (__thiscall **)(int *))(dword_83DAE0 + 12))(&dword_83DAE0);
        result = sub_407660(v15, a4);
      }
    }
    if ( !byte_8295ED )
    {
      if ( a5 )
      {
        dword_829624 = 128;
        dword_829550 = 1;
      }
    }
  }
  return result;
}

// strings: 

//==== fn 86  sub_5900F0 ====

void __stdcall sub_5900F0(char a1, int a2, unsigned __int8 a3)
{
  int v3; // eax
  void *v4[10]; // [esp+4h] [ebp-28h] BYREF

  sub_40DFA0(v4);
  v4[9] = 0;
  v3 = sub_40FB50(&dword_7E7E94, &dword_83FEA0);
  sub_40B1A0(v4, v3 + 68);
  sub_401D30(a2, 0, -1);
  sub_40FB50(&dword_7E7D98, &dword_83FEA0);
  *(_DWORD *)(sub_401740(v4) + 28) = a3;
  if ( v4[5] >= (void *)0x10 )
    operator delete(v4[0]);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 12  sub_58D960 ====

int sub_58D960()
{
  int result; // eax

  result = sub_401740(&dword_7D905C);
  *(_DWORD *)(result + 28) = 1;
  return result;
}

// strings: 

//==== fn 230  sub_549F00 ====

int __userpurge sub_549F00@<eax>(int a1@<ecx>, int a2@<eax>, void *a3, int a4, void *a5, int a6)
{
  return sub_549BC0(a3, a4, 0, 0, a5, a6, a1, a2);
}

// strings: 

//==== fn 61  sub_58EF70 ====

int __userpurge sub_58EF70@<eax>(int a1@<esi>, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
{
  _DWORD v11[9]; // [esp+Ch] [ebp-30h] BYREF
  int v12; // [esp+38h] [ebp-4h]

  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v12 = -1;
  }
  sub_55B1F0(&dword_82947C);
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v12 = -1;
  }
  sub_55C1C0(&dword_82947C, a2, a1, 0);
  v11[2] = a5;
  v11[0] = a3;
  v11[1] = a4;
  v11[5] = a8;
  v11[3] = a6;
  v11[4] = a7;
  v11[6] = a9;
  v11[7] = a10;
  return sub_4E4600(v11);
}

// strings: sub_55C1C0: bin | sub_55B1F0: pwC | sub_55B1F0: Save\Script.dat | sub_55B1F0: pwC | sub_55B1F0: pwC

//==== fn 5  sub_56A000 ====

int __stdcall sub_56A000(int a1, void *a2)
{
  int result; // eax
  char v3; // bl
  void *v4; // esi
  void *v5[5]; // [esp+10h] [ebp-28h] BYREF
  unsigned int v6; // [esp+24h] [ebp-14h]
  int v7; // [esp+34h] [ebp-4h]

  result = a1;
  v3 = 0;
  if ( a1 != 1 )
    result = 3 * (unsigned __int16)a1 / 5;
  dword_829554 = result;
  dword_829550 = (int)a2;
  if ( result <= 0 )
  {
    dword_829624 = 4;
    v4 = operator new(0x2A4u);
    v7 = 0;
    if ( v4 )
    {
      v6 = 15;
      v5[4] = 0;
      LOBYTE(v5[0]) = 0;
      sub_402130(&unk_7233B7, 0);
      LOBYTE(v7) = 1;
      v3 = 1;
      sub_5023D0(v4, 1, v5, dword_83B518 + dword_83B520, dword_83B51C + dword_83B524, dword_83B528, 0, 0, 0, 0);
    }
    v7 = 2;
    sub_413340();
    sub_410CB0();
    if ( (v3 & 1) != 0 && v6 >= 0x10 )
      operator delete(v5[0]);
    result = (int)dword_83D688;
    *((_BYTE *)dword_83D688 + 666) = 1;
    dword_829924 = 0;
  }
  else
  {
    dword_829624 = 0x4000;
    dword_829924 = 0;
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_402130: string too long | sub_5023D0: QV

//==== fn 309  sub_589A20 ====

int __userpurge sub_589A20@<eax>(int a1@<eax>, int a2, int a3, int a4, int a5, char a6, char a7)
{
  int v7; // ebx
  char v8; // di
  int result; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // edi
  _DWORD *v15; // eax
  int v16; // esi
  int v17; // esi

  v7 = a3;
  v8 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  if ( a1 <= 0 )
    a1 = 1;
  v11 = sub_40FF30(v8);
  if ( v7 )
  {
    result = sub_401740(&dword_7DD9F8);
    *(_DWORD *)(result + 28) = 0;
  }
  else
  {
    a3 = v11 + 8;
    v12 = sub_401740(&dword_7DDA14);
    *(_DWORD *)(v12 + 28) = a4;
    v13 = sub_401740(&dword_7DD9F8);
    *(_DWORD *)(v13 + 28) = a5;
    if ( a1 == 1 )
      v14 = 1;
    else
      v14 = 3 * (unsigned __int16)a1 / 5;
    result = sub_401740(&dword_7DDA30);
    *(_DWORD *)(result + 28) = v14;
  }
  if ( !byte_8295ED )
  {
    if ( a6 )
    {
      if ( v7 == 1 )
        v17 = 1;
      else
        v17 = 3 * (unsigned __int16)v7 / 5;
      sub_410590(&a2);
      result = sub_4F72C0(v17, a4, a5);
    }
    else
    {
      v15 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v15);
      if ( v7 == 1 )
        v16 = 1;
      else
        v16 = 3 * (unsigned __int16)v7 / 5;
      sub_410590(&a2);
      result = sub_4F65F0(v16, a4, a5, 0);
    }
    if ( a7 )
    {
      result = a2;
      dword_829624 = 0x80000;
      dword_829540 = 10;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 75  sub_57CBD0 ====

int __stdcall sub_57CBD0(char a1)
{
  int v1; // esi
  int v2; // esi
  void *v4[10]; // [esp+4h] [ebp-28h] BYREF

  v1 = sub_40DFA0(v4);
  v4[9] = 0;
  sub_40FB50(&dword_7D5B18, &dword_83FEA0);
  v2 = *(_DWORD *)(sub_401740(v1) + 28);
  if ( v4[5] >= (void *)0x10 )
    operator delete(v4[0]);
  return v2;
}

// strings: 

//==== fn 285  sub_58BE30 ====

int __stdcall sub_58BE30(int a1, void *a2, int a3, int a4, int a5, int a6)
{
  int v6; // ebx
  int result; // eax
  int v8; // edi
  int v9; // eax
  int v10; // eax
  int v11; // eax
  int v12; // eax
  void *v13; // esi
  void *v14; // eax

  v6 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
    return nullsub_1();
  v8 = sub_40FF30(v6);
  v9 = sub_401740(&dword_7DD544);
  *(_DWORD *)(v9 + 28) = a6;
  v10 = sub_401740(&dword_7DE84C);
  *(_DWORD *)(v10 + 28) = a3;
  v11 = sub_401740(&dword_7DD410);
  *(_DWORD *)(v11 + 28) = a4;
  v12 = sub_401740(&dword_7DD42C);
  *(_DWORD *)(v12 + 28) = a5;
  *(_DWORD *)(sub_401740(&dword_7DD8A8) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DD8C4) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE6FC) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE7A4) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7C0) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7DC) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7F8) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DD8E0) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DD8FC) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE814) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE830) + 28) = -999999;
  sub_40B1A0(&dword_7DD3D8, v8 + 40);
  v13 = a2;
  result = sub_401D30(a2, 0, -1);
  if ( !byte_8295ED )
  {
    v14 = operator new(0x27E0u);
    a2 = v14;
    if ( v14 )
      sub_4F10A0(v14, v6, v13, a3, a6);
    sub_413340();
    sub_410590(&a1);
    return sub_410CB0();
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 270  sub_545820 ====

int __usercall sub_545820@<eax>(int a1@<eax>)
{
  return *((_DWORD *)dword_83BD88 + 23 * a1);
}

// strings: 

//==== fn 85  sub_57CAE0 ====

int __usercall sub_57CAE0@<eax>(int a1@<eax>)
{
  return sub_56FC60(*((_DWORD *)dword_83A660 + a1));
}

// strings: 

//==== fn 84  sub_57CB30 ====

void *__fastcall sub_57CB30(int a1, int a2, char a3)
{
  void *result; // eax

  result = dword_83A660;
  *((_DWORD *)dword_83A660 + a2) = a1;
  if ( a3 )
    return (void *)sub_57D340(a1);
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 303  sub_58A310 ====

int __userpurge sub_58A310@<eax>(int a1@<eax>, int a2, int a3, char a4, char a5)
{
  int v5; // ebx
  char v6; // di
  int result; // eax
  int v9; // edi
  bool v10; // zf
  _DWORD *v11; // eax
  int v12; // esi
  int v13; // esi

  v5 = a3;
  v6 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  a3 = sub_40FF30(v6);
  v9 = (a1 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7DD96C) + 28) = v9;
  result = sub_401740(&dword_7DD854);
  v10 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v10 )
  {
    if ( a4 )
    {
      if ( v5 == 1 )
        v13 = 1;
      else
        v13 = 3 * (unsigned __int16)v5 / 5;
      sub_410590(&a2);
      result = sub_4F73C0(v13, v5 & 0xFFFF0000);
    }
    else
    {
      v11 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v11);
      if ( v5 == 1 )
        v12 = 1;
      else
        v12 = 3 * (unsigned __int16)v5 / 5;
      sub_410590(&a2);
      result = sub_4F6830(v12, v9);
    }
    if ( a5 )
    {
      dword_829624 = 0x80000;
      dword_829540 = 6;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 13  sub_58D940 ====

int sub_58D940()
{
  int result; // eax

  result = sub_401740(&dword_7D905C);
  *(_DWORD *)(result + 28) = 0;
  return result;
}

// strings: 

//==== fn 125  sub_50F240 ====

int __stdcall sub_50F240(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521F10(a1, 0, 100, 100, dword_83A8B8 / 2, dword_83A8BC / 2);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 159  sub_50E0B0 ====

int __stdcall sub_50E0B0(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521A90(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 149  sub_50E4F0 ====

int __stdcall sub_50E4F0(int a1, int a2, char a3)
{
  int result; // eax
  _BYTE v4[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v4) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5219A0(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 151  sub_50E3E0 ====

int __stdcall sub_50E3E0(int a1, int a2, char a3)
{
  int result; // eax
  _BYTE v4[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v4) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5218A0(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 153  sub_50E2D0 ====

int __stdcall sub_50E2D0(int a1, int a2, char a3)
{
  int result; // eax
  _BYTE v4[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v4) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5217A0(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 170  sub_50DB70 ====

int __stdcall sub_50DB70(int a1, int a2, int a3, char a4)
{
  int result; // eax
  _BYTE v5[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v5) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5211A0(a1, a2, a3);
    if ( !a4 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 172  sub_50DA60 ====

int __stdcall sub_50DA60(int a1, int a2, int a3, char a4)
{
  int result; // eax
  _BYTE v5[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v5) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5210A0(a1, a2, a3);
    if ( !a4 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 142  sub_50E7F0 ====

int __stdcall sub_50E7F0(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521D60(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 144  sub_50E6F0 ====

int __stdcall sub_50E6F0(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521C70(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 146  sub_50E5F0 ====

int __stdcall sub_50E5F0(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521B80(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 135  sub_50EC20 ====

int __stdcall sub_50EC20(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  _BYTE v8[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v8) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_522150(a1, a2, a3, a4, a5, a6, 1);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 137  sub_50EAF0 ====

int __stdcall sub_50EAF0(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  _BYTE v8[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v8) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_522030(a1, a2, a3, a4, a5, a6);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 139  sub_50E9C0 ====

int __stdcall sub_50E9C0(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  _BYTE v8[12]; // [esp+10h] [ebp-Ch] BYREF

  result = *(_DWORD *)(sub_40F680(v8) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521F10(a1, a2, a3, a4, a5, a6);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 126  sub_50F1B0 ====

int __stdcall sub_50F1B0(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521E80(a1, 0, 100, 100, dword_83A8B8 / 2, dword_83A8BC / 2);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 160  sub_50E040 ====

int __stdcall sub_50E040(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521A20(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 150  sub_50E470 ====

int __stdcall sub_50E470(int a1, int a2, char a3)
{
  int result; // eax
  bool v4; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v4 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v4 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521920(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 152  sub_50E360 ====

int __stdcall sub_50E360(int a1, int a2, char a3)
{
  int result; // eax
  bool v4; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v4 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v4 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521820(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 154  sub_50E250 ====

int __stdcall sub_50E250(int a1, int a2, char a3)
{
  int result; // eax
  bool v4; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v4 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v4 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521720(a1, a2);
    if ( !a3 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 171  sub_50DAF0 ====

int __stdcall sub_50DAF0(int a1, int a2, int a3, char a4)
{
  int result; // eax
  bool v5; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v5 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v5 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521120(a1, a2, a3);
    if ( !a4 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 173  sub_50D9E0 ====

int __stdcall sub_50D9E0(int a1, int a2, int a3, char a4)
{
  int result; // eax
  bool v5; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v5 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v5 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521020(a1, a2, a3);
    if ( !a4 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 143  sub_50E780 ====

int __stdcall sub_50E780(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521CF0(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 145  sub_50E680 ====

int __stdcall sub_50E680(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521C00(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 147  sub_50E580 ====

int __stdcall sub_50E580(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521B10(a1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 136  sub_50EB90 ====

int __stdcall sub_50EB90(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  bool v8; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v8 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v8 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5220C0(a1, a2, a3, a4, a5, a6, 1);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 138  sub_50EA60 ====

int __stdcall sub_50EA60(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  bool v8; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v8 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v8 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521FA0(a1, a2, a3, a4, a5, a6, 1);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 140  sub_50E930 ====

int __stdcall sub_50E930(int a1, int a2, int a3, int a4, int a5, int a6, char a7)
{
  int result; // eax
  bool v8; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v8 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0xFFFFFF;
  if ( v8 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_521E80(a1, a2, a3, a4, a5, a6);
    if ( !a7 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 63  sub_58EDB0 ====

int __stdcall sub_58EDB0(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8)
{
  _DWORD v9[11]; // [esp+4h] [ebp-2Ch] BYREF

  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v9[10] = -1;
  }
  sub_55C150();
  v9[0] = a1;
  v9[2] = a3;
  v9[1] = a2;
  v9[3] = a4;
  v9[5] = a6;
  v9[4] = a5;
  v9[6] = a7;
  v9[7] = a8;
  return sub_4E4600(v9);
}

// strings: 

//==== fn 235  sub_548AF0 ====

int __userpurge sub_548AF0@<eax>(int a1@<eax>, int a2@<ecx>, int a3, int a4, char a5, char a6)
{
  char v6; // bl
  int result; // eax
  int v10; // esi
  int v11; // edi
  bool v12; // zf
  _DWORD *v13; // eax
  int v14; // ebx
  int v15; // ecx
  _DWORD *v16; // eax
  int v17; // ebx
  int v18; // ecx

  v6 = a3;
  if ( !(unsigned __int8)sub_40FEB0(a3) )
    return nullsub_1();
  sub_40FE30(v6);
  v10 = (a2 << 8) / 100;
  *(_DWORD *)(sub_401740(&dword_7E89D8) + 28) = v10;
  v11 = (a1 << 8) / 100;
  result = sub_401740(&dword_7E89F4);
  v12 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v11;
  if ( v12 )
  {
    if ( a5 )
    {
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a4 == 1 )
          v17 = 1;
        else
          v17 = 3 * (unsigned __int16)a4 / 5;
      }
      else
      {
        if ( a4 == 1 )
          v18 = 1;
        else
          v18 = 3 * (unsigned __int16)a4 / 5;
        v17 = v18 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a3);
      result = sub_4F6560(v17, a4 & 0xFFFF0000, v10);
    }
    else
    {
      v13 = (_DWORD *)sub_4104B0(&a3);
      sub_4F81E0(*v13);
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a4 == 1 )
          v14 = 1;
        else
          v14 = 3 * (unsigned __int16)a4 / 5;
      }
      else
      {
        if ( a4 == 1 )
          v15 = 1;
        else
          v15 = 3 * (unsigned __int16)a4 / 5;
        v14 = v15 * (32 - dword_82A13C) / 16;
      }
      v16 = (_DWORD *)sub_4104B0(&a3);
      result = sub_4F5E80(*v16, v14, v11);
    }
    if ( a6 )
    {
      result = a3;
      dword_829624 = 512;
      dword_829548 = 3;
      dword_829544 = a3;
    }
  }
  return result;
}

// strings: 

//==== fn 66  sub_58F060 ====

int sub_58F060()
{
  int v0; // esi
  int v1; // eax
  int v2; // eax
  char *v3; // edi
  int *v4; // eax
  int v5; // esi
  int v6; // esi
  int v7; // esi
  void *v9[5]; // [esp+Ch] [ebp-54h] BYREF
  unsigned int v10; // [esp+20h] [ebp-40h]
  void *v11[5]; // [esp+28h] [ebp-38h] BYREF
  unsigned int v12; // [esp+3Ch] [ebp-24h]
  int v13; // [esp+44h] [ebp-1Ch]
  _BYTE v14[4]; // [esp+4Ch] [ebp-14h] BYREF
  int v15; // [esp+50h] [ebp-10h]
  int v16; // [esp+5Ch] [ebp-4h]

  v15 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28);
  v0 = sub_40DFA0(v11);
  v16 = 0;
  v1 = sub_40FB50(&dword_7E4624, &dword_83FEA0);
  v2 = sub_40FB50(v0, v1 + 132);
  v16 = -1;
  v3 = (char *)(v2 + 28);
  if ( v12 >= 0x10 )
    operator delete(v11[0]);
  v12 = 15;
  v11[4] = 0;
  LOBYTE(v11[0]) = 0;
  v4 = (int *)sub_40F680(v14);
  v13 = *v4;
  if ( v4[1] )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      v16 = 1;
      sub_559FB0();
      atexit(sub_636A00);
      v16 = -1;
    }
    sub_55B1F0(&dword_82947C);
    v15 = *(_DWORD *)(sub_401740(&dword_7E4774) + 28);
    v5 = sub_40B1A0(&dword_7E2C70, v3 + 40) + 28;
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      v16 = 2;
      sub_559FB0();
      atexit(sub_636A00);
      v16 = -1;
    }
    sub_55C1C0(&dword_82947C, v5, v15, 0);
    sub_4E7B10((int)dword_829904, v3);
    sub_401740(&dword_7E4790);
    sub_4E4D40();
  }
  else
  {
    sub_401740(&dword_7E4774);
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      v16 = 3;
      sub_559FB0();
      atexit(sub_636A00);
      v16 = -1;
    }
    sub_55C150();
    sub_401740(&dword_7E4790);
    sub_4E4D40();
  }
  v6 = *(_DWORD *)(sub_401740(&dword_7E4790) + 28);
  if ( (dword_8294B8 & 1) == 0 )
  {
    dword_8294B8 |= 1u;
    sub_517B90();
    atexit(sub_63CF80);
  }
  sub_517DD0(&dword_8294BC, v6);
  v15 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28);
  sub_40DFA0(v9);
  v16 = 4;
  sub_40FB50(&dword_7E4624, &dword_83FEA0);
  sub_414400();
  v16 = -1;
  if ( v10 >= 0x10 )
    operator delete(v9[0]);
  v10 = 15;
  v9[4] = 0;
  LOBYTE(v9[0]) = 0;
  v7 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28) - 1;
  *(_DWORD *)(sub_401740(&dword_7E4640) + 28) = v7;
  return sub_56FD10();
}

// strings: sub_517B90:  *D | sub_517B90:  kA | sub_55C1C0: bin

//==== fn 407  sub_545650 ====

void sub_545650()
{
  int v0; // esi
  _DWORD *v1; // eax

  if ( dword_83D478 )
  {
    sub_54A790(dword_83D478);
    if ( dword_83D478 )
    {
      v0 = dword_83D478 + 380;
      v1 = dword_83D47C;
      if ( dword_83D47C != *(void **)(dword_83D478 + 380) )
      {
        **((_DWORD **)dword_83D47C + 1) = *(_DWORD *)dword_83D47C;
        *(_DWORD *)(*v1 + 4) = v1[1];
        operator delete(v1);
        --*(_DWORD *)(v0 + 4);
      }
    }
    dword_83D478 = 0;
  }
}

// strings: 

//==== fn 121  sub_50F4A0 ====

int __stdcall sub_50F4A0(int a1, char a2)
{
  int result; // eax
  _BYTE v3[8]; // [esp+10h] [ebp-8h] BYREF

  result = *(_DWORD *)(sub_40F680(v3) + 4);
  if ( result )
  {
    result = sub_401740(&dword_7D37E0);
    *(_DWORD *)(result + 28) = 0;
  }
  if ( !byte_8295ED )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_522150(a1, 0, 100, 100, dword_83A8B8 / 2, dword_83A8BC / 2, 1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 122  sub_50F410 ====

int __stdcall sub_50F410(int a1, char a2)
{
  int result; // eax
  bool v3; // zf

  *(_DWORD *)(sub_401740(&dword_7D37E0) + 28) = 1;
  result = sub_401740(&dword_7D37FC);
  v3 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v3 )
  {
    if ( (dword_829524 & 1) == 0 )
      dword_829524 |= 1u;
    result = sub_5220C0(a1, 0, 100, 100, dword_83A8B8 / 2, dword_83A8BC / 2, 1);
    if ( !a2 )
    {
      dword_829624 = 128;
      dword_829550 = 0;
    }
  }
  return result;
}

// strings: 

//==== fn 106  sub_50CA70 ====

void __stdcall sub_50CA70(void *a1, int a2, int a3, int a4, int a5, unsigned int a6, int a7)
{
  if ( byte_8295ED && !byte_8295EC )
  {
    byte_8295ED = 0;
    dword_829568 = -98;
    sub_401D30(&a1, 0, -1);
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_401D30(&dword_82948C, 0, -1);
  }
  if ( a6 >= 0x10 )
    operator delete(a1);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 77  sub_57CB20 ====

int __usercall sub_57CB20@<eax>(int a1@<eax>)
{
  return sub_56FC60(*((_DWORD *)Buffer + a1));
}

// strings: 

//==== fn 29  sub_50C540 ====

void __thiscall sub_50C540(void *this, char a2, void *a3, int a4, int a5, int a6, int a7, unsigned int a8, int a9)
{
  int v9; // eax

  if ( *(_DWORD *)(sub_401740(&dword_7E2474) + 28) )
  {
    if ( a8 < 0x10 )
      return;
    goto LABEL_8;
  }
  if ( a2 )
  {
    sub_56B700(this);
    v9 = sub_410C10();
    sub_40B1A0(&dword_7E25A8, v9 + 40);
    sub_401D30(&a3, 0, -1);
  }
  else
  {
    *(_DWORD *)(sub_401740(&dword_7E2538) + 28) = 1;
  }
  if ( a8 >= 0x10 )
LABEL_8:
    operator delete(a3);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 293  sub_58B130 ====

int __stdcall sub_58B130(int a1, int a2, int a3, int a4, int a5, int a6, int a7, void *a8, int a9)
{
  int v9; // edi
  int result; // eax
  int v11; // eax
  int v12; // eax
  int v13; // eax
  int v14; // eax
  int v15; // eax
  int v16; // eax
  int v17; // eax
  void *v18; // ebx
  bool v19; // zf
  int v20; // esi
  void *v21; // eax

  v9 = a1;
  if ( (unsigned __int8)sub_40FFB0(a1) )
    return nullsub_1();
  sub_40FF30(v9);
  v11 = sub_401740(&dword_7DD544);
  *(_DWORD *)(v11 + 28) = a5;
  v12 = sub_401740(&dword_7DE84C);
  *(_DWORD *)(v12 + 28) = a2;
  v13 = sub_401740(&dword_7DD410);
  *(_DWORD *)(v13 + 28) = a3;
  v14 = sub_401740(&dword_7DD42C);
  *(_DWORD *)(v14 + 28) = a4;
  *(_DWORD *)(sub_401740(&dword_7DD8A8) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DD8C4) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE6FC) + 28) = 256;
  *(_DWORD *)(sub_401740(&dword_7DE7A4) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7C0) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7DC) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DE7F8) + 28) = 100;
  *(_DWORD *)(sub_401740(&dword_7DD8E0) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DD8FC) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE814) + 28) = -999999;
  *(_DWORD *)(sub_401740(&dword_7DE830) + 28) = -999999;
  v15 = sub_401740(&dword_7DD560);
  *(_DWORD *)(v15 + 28) = a6;
  v16 = sub_401740(&dword_7DD57C);
  *(_DWORD *)(v16 + 28) = a7;
  v17 = sub_401740(&dword_7DD598);
  v18 = a8;
  *(_DWORD *)(v17 + 28) = a8;
  result = sub_401740(&dword_7DD5B4);
  v19 = byte_8295ED == 0;
  v20 = a9;
  *(_DWORD *)(result + 28) = a9;
  if ( v19 )
  {
    v21 = operator new(0x27E0u);
    a8 = v21;
    if ( v21 )
      sub_4F0D80(v21, v9, a2, a3, a5, a6, a7, v18, v20);
    sub_413340();
    sub_410590(&a1);
    return sub_410CB0();
  }
  return result;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation

//==== fn 83  sub_57CAF0 ====

int __usercall sub_57CAF0@<eax>(int a1@<eax>)
{
  return sub_56FC60(*((_DWORD *)dword_83A600 + a1));
}

// strings: 

//==== fn 82  sub_57CB50 ====

void *__fastcall sub_57CB50(int a1, int a2, char a3)
{
  void *result; // eax

  result = dword_83A600;
  *((_DWORD *)dword_83A600 + a2) = a1;
  if ( a3 )
    return (void *)sub_57D340(a1);
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 35  sub_56AAE0 ====

int __stdcall sub_56AAE0(int a1)
{
  char v1; // al
  _DWORD v3[27]; // [esp+8h] [ebp-6Ch] BYREF

  v3[0] = &CFile::`vftable';
  v3[16] = 0;
  v3[8] = 0;
  v3[9] = 0;
  v3[26] = 0;
  v1 = sub_4E4150(v3, dword_829920, a1, 0);
  v3[0] = &CFile::`vftable';
  if ( v1 )
  {
    sub_4E3720();
    return 1;
  }
  else
  {
    sub_4E3720();
    return 0;
  }
}

// strings: pwC | pwC | sub_4D32C0: pwC | sub_4D32C0: pwC | sub_4D32C0: pwC | sub_4D32C0: pwC

//==== fn 237  sub_548740 ====

int __userpurge sub_548740@<eax>(int a1@<eax>, int a2, int a3, char a4, char a5)
{
  int v5; // ebx
  char v6; // si
  int result; // eax
  int v9; // ebx
  bool v10; // zf
  _DWORD *v11; // eax
  int v12; // esi
  int v13; // ecx
  int v14; // esi
  int v15; // ecx

  v5 = a3;
  v6 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  sub_40FE30(v6);
  v9 = (v5 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7E8A9C) + 28) = v9;
  result = sub_401740(&dword_7E8984);
  v10 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v10 )
  {
    if ( a4 )
    {
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a1 == 1 )
          v14 = 1;
        else
          v14 = 3 * (unsigned __int16)a1 / 5;
      }
      else
      {
        if ( a1 == 1 )
          v15 = 1;
        else
          v15 = 3 * (unsigned __int16)a1 / 5;
        v14 = v15 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a2);
      result = sub_4F73C0(v14, a1 & 0xFFFF0000);
    }
    else
    {
      v11 = (_DWORD *)sub_4104B0(&a2);
      sub_4F81E0(*v11);
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a1 == 1 )
          v12 = 1;
        else
          v12 = 3 * (unsigned __int16)a1 / 5;
      }
      else
      {
        if ( a1 == 1 )
          v13 = 1;
        else
          v13 = 3 * (unsigned __int16)a1 / 5;
        v12 = v13 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a2);
      result = sub_4F6830(v12, v9);
    }
    if ( a5 )
    {
      dword_829624 = 512;
      dword_829548 = 4;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 3  sub_569B70 ====

void __stdcall sub_569B70(int a1, int a2, int a3, void *a4)
{
  void *v4; // eax

  if ( dword_829D8C != 2 && (!(_BYTE)a4 || dword_829618 != 9) )
  {
    v4 = operator new(0x1C8u);
    if ( v4 )
      sub_54F0A0(v4, a2, a3, a4);
    sub_413340();
    sub_42D0F0();
    dword_829624 = 0x2000;
  }
}

// strings: sub_54F0A0: .nmv | sub_54F0A0: `/D | sub_54F0A0: `/D | sub_54F0A0: `/D | sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation

//==== fn 76  sub_57CBB0 ====

void *__fastcall sub_57CBB0(int a1, int a2, char a3)
{
  void *result; // eax

  result = Buffer;
  *((_DWORD *)Buffer + a2) = a1;
  if ( a3 )
    return (void *)sub_57D340(a1);
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 27  sub_50C510 ====

int __stdcall sub_50C510(int a1)
{
  sub_40B1A0(&dword_7E2A78, &dword_83FE60);
  return sub_401D30(a1, 0, -1);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 24  sub_50C790 ====

int __stdcall sub_50C790(char a1)
{
  int result; // eax

  result = *(_DWORD *)(sub_401740(&dword_7E2474) + 28);
  if ( !result )
  {
    if ( a1 )
    {
      if ( (dword_829478 & 1) == 0 )
      {
        dword_829478 |= 1u;
        sub_559FB0();
        atexit(sub_636A00);
      }
      return sub_5564A0(-1, -1, 1);
    }
    else
    {
      byte_82956D = 1;
    }
  }
  return result;
}

// strings: sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat

//==== fn 101  sub_50CCA0 ====

int sub_50CCA0()
{
  int result; // eax

  result = sub_401740(&dword_7DAEC4);
  *(_DWORD *)(result + 28) = 1;
  return result;
}

// strings: 

//==== fn 87  sub_5903D0 ====

int __fastcall sub_5903D0(int a1, int a2, int a3, void *a4, unsigned __int8 a5)
{
  _DWORD *v6; // eax
  int v7; // esi
  int v8; // edx
  int v10; // eax
  bool v11; // zf
  void *v12; // eax

  if ( byte_8295EC )
  {
    if ( dword_83A528 )
    {
      v6 = (_DWORD *)sub_410C70();
      if ( dword_829558 < (unsigned int)((v6[1] - *v6) >> 2) )
      {
        sub_414400();
        v7 = dword_829558;
        v8 = *(_DWORD *)sub_410C70();
        ++dword_829558;
        return *(_DWORD *)(v8 + 4 * v7);
      }
    }
  }
  *(_DWORD *)(sub_401740(&dword_7E7DEC) + 28) = (unsigned __int8)a4;
  *(_DWORD *)(sub_401740(&dword_7E7ECC) + 28) = a3;
  if ( a1 != 1 )
    a1 = 3 * (unsigned __int16)a1 / 5;
  *(_DWORD *)(sub_401740(&dword_7E7EB0) + 28) = a1;
  v10 = sub_401740(&dword_7E7EE8);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(v10 + 28) = a5;
  dword_829624 = 0x8000;
  if ( v11 )
  {
    if ( dword_83D660 )
    {
      if ( (unsigned __int8)sub_507740(dword_83D660) )
      {
        sub_5083D0();
        dword_82962C = 1;
        return 0;
      }
      if ( dword_83D660 )
        (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D660 + 48))(dword_83D660);
    }
    v12 = operator new(0x234u);
    if ( v12 )
      sub_5075F0(v12);
    sub_413340();
    sub_40DE50();
    sub_507E60();
    if ( (dword_828D8C & 1) == 0 )
    {
      dword_828D8C |= 1u;
      dword_828D90 = 0;
      dword_828D9C = 0;
      byte_828DA0 = 0;
      atexit(nullsub_4);
    }
    sub_523100(&dword_828D90);
    dword_82962C = 1;
    if ( a5 )
    {
      if ( (dword_829478 & 1) == 0 )
      {
        dword_829478 |= 1u;
        sub_559FB0();
        atexit(sub_636A00);
      }
      sub_5564A0(0, -1, 1);
    }
  }
  return 0;
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat

//==== fn 100  sub_50CCC0 ====

int sub_50CCC0()
{
  int result; // eax

  result = sub_401740(&dword_7DAEC4);
  *(_DWORD *)(result + 28) = 0;
  return result;
}

// strings: 

//==== fn 281  sub_546520 ====

BOOL __usercall sub_546520@<eax>(char a1@<al>)
{
  return (unsigned __int8)sub_40FEB0(a1) != 0;
}

// strings: 

//==== fn 326  sub_5885D0 ====

int __stdcall sub_5885D0(char a1, int a2, unsigned __int8 a3, unsigned __int8 a4, unsigned __int8 a5)
{
  unsigned __int8 v5; // bl
  char v6; // si
  int result; // eax
  int v8; // esi
  int v9; // edi
  int v10; // edi
  bool v11; // zf
  int v12; // eax
  int v13; // eax

  v5 = a5;
  v6 = a1;
  if ( !(unsigned __int8)sub_40FFB0(a1) )
    return nullsub_1();
  v8 = sub_40FF30(v6);
  sub_40B1A0(&dword_7DE788, v8 + 40);
  sub_401D30(a2, 0, -1);
  v9 = a3;
  *(_DWORD *)(sub_401740(&dword_7DDF1C) + 28) = v9;
  v10 = a4;
  *(_DWORD *)(sub_401740(&dword_7DDF38) + 28) = v10;
  result = sub_401740(&dword_7DDF54);
  v11 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v5;
  if ( v11 )
  {
    v12 = sub_410590(&a1);
    *(_BYTE *)(*(_DWORD *)v12 + 10198) = a3;
    v13 = sub_410590(&a1);
    *(_BYTE *)(*(_DWORD *)v13 + 376) = a4;
    result = *(_DWORD *)sub_410590(&a1);
    *(_BYTE *)(result + 10199) = v5;
  }
  return result;
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 191  sub_510010 ====

int __userpurge sub_510010@<eax>(int a1@<eax>, int a2@<ecx>, int a3, int a4, int a5, char a6)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51F4E0((a2 << 8) / 100, (a1 << 8) / 100, a4, a5);
  if ( !byte_8295ED )
  {
    if ( a6 )
    {
      dword_829624 = 128;
      dword_829550 = 12;
    }
  }
  return result;
}

// strings: 

//==== fn 400  sub_56EC50 ====

void __stdcall sub_56EC50(int a1)
{
  _DWORD *v1; // eax
  void *v2[5]; // [esp+4h] [ebp-28h] BYREF
  unsigned int v3; // [esp+18h] [ebp-14h]
  int v4; // [esp+28h] [ebp-4h]

  if ( a1 >= 0 )
  {
    sub_40DFA0(v2);
    v4 = 0;
    sub_40FB50(&dword_7E65C0, &dword_83FEA0);
    sub_414400();
    v4 = -1;
    if ( v3 >= 0x10 )
      operator delete(v2[0]);
    v3 = 15;
    v2[4] = 0;
    LOBYTE(v2[0]) = 0;
    if ( !byte_8295ED && *(_DWORD *)sub_42CDF0(&a1) )
    {
      v1 = (_DWORD *)sub_42CDF0(&a1);
      (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v1 + 48))(*v1);
    }
  }
  else if ( !byte_8295ED )
  {
    sub_54DD90();
  }
}

// strings: 

//==== fn 78  sub_57CB90 ====

void *__fastcall sub_57CB90(int a1, int a2, char a3)
{
  void *result; // eax

  result = dword_83A5F0;
  *((_DWORD *)dword_83A5F0 + a2) = a1;
  if ( a3 )
    return (void *)sub_57D340(a1);
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 194  sub_50FEE0 ====

int __stdcall sub_50FEE0(int a1, char a2)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51EE90(a1, 0, 0);
  if ( !byte_8295ED )
  {
    if ( a2 )
    {
      dword_829624 = 128;
      dword_829550 = 15;
    }
  }
  return result;
}

// strings: 

//==== fn 55  sub_50C9E0 ====

int sub_50C9E0()
{
  int result; // eax

  result = sub_401740(&dword_7DCBC0);
  *(_DWORD *)(result + 28) = 0;
  return result;
}

// strings: 

//==== fn 381  sub_511980 ====

_DWORD *__stdcall sub_511980(void *a1, int a2, int a3, int a4, int a5)
{
  _DWORD *result; // eax
  _BYTE v6[12]; // [esp+14h] [ebp-18h] BYREF
  int v7; // [esp+28h] [ebp-4h]

  if ( !*(_DWORD *)(sub_40F680(v6) + 4)
    || *(void **)(sub_401740(&dword_7C8B80) + 28) != a1
    || (result = (_DWORD *)sub_401740(&dword_7C8B9C), !result[7]) )
  {
    if ( *((int *)dword_83BD18 + 16 * (_DWORD)a1 + 14) < 0 )
    {
      sub_414BC0();
      sub_414BC0();
    }
    else
    {
      *(_DWORD *)(sub_401740(&dword_7C8B80) + 28) = a1;
      *(_DWORD *)(sub_401740(&dword_7C8B9C) + 28) = a2;
      *(_DWORD *)(sub_401740(&dword_7C8BB8) + 28) = a3;
      *(_DWORD *)(sub_401740(&dword_7C8BD4) + 28) = a4;
      *(_DWORD *)(sub_401740(&dword_7C8BF0) + 28) = 0;
      *(_DWORD *)(sub_401740(&dword_7C8C0C) + 28) = 0;
    }
    result = dword_83A610;
    if ( !*((_DWORD *)dword_83A610 + (_DWORD)a1) )
    {
      *((_DWORD *)dword_83A610 + (_DWORD)a1) = 1;
      result = (_DWORD *)sub_57D340();
    }
    if ( !byte_8295ED )
    {
      dword_829570 = 0;
      if ( (dword_829478 & 1) == 0 )
      {
        dword_829478 |= 1u;
        v7 = 0;
        sub_559FB0();
        atexit(sub_636A00);
        v7 = -1;
      }
      return (_DWORD *)sub_559E60(a1, a2, a3, a4, a5);
    }
  }
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 56  sub_50C990 ====

int __stdcall sub_50C990(int a1, unsigned __int8 a2)
{
  int result; // eax

  *(_DWORD *)(sub_401740(&dword_7DCBC0) + 28) = 1;
  *(_DWORD *)(sub_401740(&dword_7DCCF4) + 28) = a1;
  result = sub_401740(&dword_7DCCD8);
  *(_DWORD *)(result + 28) = a2;
  return result;
}

// strings: 

//==== fn 94  sub_50D300 ====

void __thiscall sub_50D300(_DWORD *this)
{
  int v2; // eax
  unsigned int v3; // ecx
  int v4; // edi
  unsigned int v5; // edx
  _DWORD *v6; // eax
  void **v7; // eax
  int v8; // eax
  bool v9; // cf
  void **v10; // ecx
  int v11; // eax
  char *v12; // eax
  int v13; // eax
  char *v14; // eax
  int v15; // eax
  char *v16; // eax
  int v17; // eax
  int v18; // esi
  _DWORD *v19; // eax
  char *v20; // ebx
  unsigned int v21; // edi
  unsigned int v22; // eax
  int v23; // eax
  int *v24; // eax
  int *v25; // esi
  int i; // ebx
  int v27; // eax
  int v28; // eax
  int v29; // eax
  int j; // eax
  _DWORD *v31; // edi
  void *v32[4]; // [esp+Ch] [ebp-34h] BYREF
  unsigned int v33; // [esp+1Ch] [ebp-24h]
  unsigned int v34; // [esp+20h] [ebp-20h]
  char v35[4]; // [esp+2Ch] [ebp-14h]
  int v36; // [esp+30h] [ebp-10h]
  int v37; // [esp+3Ch] [ebp-4h]

  sub_50CDB0((int)this);
  if ( byte_8295ED )
  {
    v36 = *(_DWORD *)(sub_401740(&dword_7DB084) + 28);
    if ( v36 >= 0 )
    {
      v2 = sub_40C3E0(&unk_762D50, 2);
      if ( v2 != -1 )
      {
        v3 = 15;
        v4 = v2 + 2;
        v34 = 15;
        v33 = 0;
        LOBYTE(v32[0]) = 0;
        v37 = 0;
        v5 = this[5];
        while ( 1 )
        {
          if ( v5 < 0x10 )
            v6 = this;
          else
            v6 = (_DWORD *)*this;
          v35[0] = *((_BYTE *)v6 + v4);
          v7 = (void **)v32[0];
          if ( v3 < 0x10 )
            v7 = v32;
          v8 = (int)v7 + v33;
          v9 = v3 < 0x10;
          v10 = (void **)v32[0];
          if ( v9 )
            v10 = v32;
          if ( v8 )
            v8 -= (int)v10;
          sub_40AA70(v8, 1u, v35[0]);
          v5 = this[5];
          ++v4;
          v11 = v5 < 0x10 ? (int)this : *this;
          if ( *(char *)(v11 + v4) < 48 || (v5 < 0x10 ? (v12 = (char *)this) : (v12 = (char *)*this), v12[v4] > 57) )
          {
            v13 = v5 < 0x10 ? (int)this : *this;
            if ( *(char *)(v13 + v4) < 65 || (v5 < 0x10 ? (v14 = (char *)this) : (v14 = (char *)*this), v14[v4] > 90) )
            {
              v15 = v5 < 0x10 ? (int)this : *this;
              if ( *(char *)(v15 + v4) < 97 || (v5 < 0x10 ? (v16 = (char *)this) : (v16 = (char *)*this), v16[v4] > 122) )
              {
                v17 = v5 < 0x10 ? (int)this : *this;
                if ( *(_BYTE *)(v17 + v4) != 95 )
                  break;
              }
            }
          }
          v3 = v34;
        }
        v18 = v36;
        if ( v36 )
        {
          v19 = (char *)dword_83BD88 + 92 * v36;
          do
          {
            if ( *(v19 - 23) != *v19 )
              break;
            v19 -= 23;
            --v18;
          }
          while ( v18 );
        }
        *(_DWORD *)v35 = (dword_83BD8C - (int)dword_83BD88) / 92;
        if ( v18 < *(int *)v35 )
        {
          v20 = (char *)dword_83BD88 + 92 * v18 + 4;
          while ( 1 )
          {
            v21 = *((_DWORD *)v20 + 4);
            v22 = v33;
            if ( v33 >= v21 )
              v22 = *((_DWORD *)v20 + 4);
            if ( !sub_4018F0(v22) && v33 >= v21 && v33 == v21 )
              break;
            ++v18;
            v20 += 92;
            if ( v18 >= *(int *)v35 )
              goto LABEL_57;
          }
          v36 = v18;
        }
LABEL_57:
        v23 = sub_40FB50(&dword_7DB4E4, &dword_83FEA0);
        v24 = (int *)sub_4102A0(v23 + 132);
        v25 = (int *)v24[1];
        for ( i = *v24; v25; v25 = j != i ? (int *)j : 0 )
        {
          v27 = sub_401740(&dword_7D98E4);
          if ( *(_DWORD *)(v27 + 28) != v36 )
          {
            v28 = sub_401740(&dword_7D98E4);
            if ( *((_DWORD *)dword_83BD88 + 23 * *(_DWORD *)(v28 + 28)) == *((_DWORD *)dword_83BD88 + 23 * v36) )
            {
              v29 = sub_401740(&dword_7D98E4);
              *(_DWORD *)(v29 + 28) = v36;
            }
          }
          for ( j = *v25; !j; i += 4 )
            j = *(_DWORD *)(i + 4);
        }
        if ( v34 >= 0x10 )
          operator delete(v32[0]);
      }
    }
  }
  else
  {
    v31 = dword_83D688;
    if ( dword_83D688 )
    {
      dword_829624 = 4;
      sub_40A930((int)this, 0, 0xFFFFFFFF);
      sub_500ED0(v31);
      if ( v31[103] || v31[85] )
        v31[103] = sub_500AC0;
    }
    dword_829924 = 0;
  }
}

// strings: @h | QV | sub_40AA70: invalid string position | sub_40AA70: string too long | sub_40AA70: string too long | sub_40A930: invalid string position | sub_40A930: string too long | sub_40A930: string too long

//==== fn 175  sub_50F860 ====

int __stdcall sub_50F860(int a1, char a2)
{
  int v2; // esi
  int result; // eax

  if ( a1 == 1 )
    v2 = 1;
  else
    v2 = 3 * (unsigned __int16)a1 / 5;
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
  }
  result = sub_551D10(&dword_82947C, v2, 1);
  if ( !a2 )
  {
    dword_829624 = 128;
    dword_829550 = 0;
  }
  return result;
}

// strings: sub_551D10: list<T> too long | sub_551D10: list<T> too long

//==== fn 104  sub_50CA20 ====

void sub_50CA20()
{
  byte_8295F0 = 0;
  if ( (dword_82962C & 0x400) != 0 )
    dword_82962C = 1;
}

// strings: 

//==== fn 251  sub_546AB0 ====

int __userpurge sub_546AB0@<eax>(
        int a1@<eax>,
        int a2,
        int a3,
        int a4,
        int a5,
        int a6,
        int a7,
        int a8,
        int a9,
        int a10,
        char a11)
{
  int v11; // ebx
  char v12; // si
  int result; // eax
  int v15; // eax
  int v16; // eax
  int v17; // eax
  int v18; // edx
  int v19; // eax
  int v20; // edi
  int v21; // ebx
  int v22; // eax
  int v23; // ecx
  bool v24; // zf
  _DWORD *v25; // eax
  int v26; // esi
  int v27; // ecx
  _DWORD *v28; // eax
  int v29; // esi
  int v30; // ecx
  _DWORD v31[7]; // [esp+Ch] [ebp-1Ch]

  v11 = a8;
  v12 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  sub_40FE30(v12);
  v31[0] = 0;
  v31[1] = 16;
  v31[2] = 32;
  v31[3] = 128;
  v31[4] = 256;
  v31[5] = 512;
  v31[6] = 0x100000;
  if ( a4 == 1 )
    a8 = 1;
  else
    a8 = 3 * (unsigned __int16)a4 / 5;
  v15 = sub_401740(&dword_7E8CE8);
  *(_DWORD *)(v15 + 28) = a8;
  v16 = sub_401740(&dword_7E8D04);
  *(_DWORD *)(v16 + 28) = a5;
  v17 = sub_401740(&dword_7E8D58);
  v18 = a7;
  *(_DWORD *)(v17 + 28) = a6;
  a8 = v31[v18];
  v19 = sub_401740(&dword_7E8D20);
  *(_DWORD *)(v19 + 28) = a8;
  v20 = (a1 << 8) / 100;
  *(_DWORD *)(sub_401740(&dword_7E8D3C) + 28) = v20;
  v21 = (v11 << 8) / 100;
  v22 = sub_401740(&dword_7E8D74);
  v23 = a9;
  *(_DWORD *)(v22 + 28) = v21;
  a7 = (v23 << 8) / 100;
  result = sub_401740(&dword_7E8D90);
  v24 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a7;
  if ( v24 )
  {
    if ( (_BYTE)a10 )
    {
      v29 = 1;
      if ( a4 == 1 )
        a10 = 1;
      else
        a10 = 3 * (unsigned __int16)a4 / 5;
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a3 != 1 )
          v29 = 3 * (unsigned __int16)a3 / 5;
      }
      else
      {
        if ( a3 == 1 )
          v30 = 1;
        else
          v30 = 3 * (unsigned __int16)a3 / 5;
        v29 = v30 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a2);
      result = sub_4F6210(v29, a3 & 0xFFFF0000, a10, a5, a6, a8, v20, v21);
    }
    else
    {
      v25 = (_DWORD *)sub_4104B0(&a2);
      sub_4F81E0(*v25);
      v26 = 1;
      if ( a4 == 1 )
        a10 = 1;
      else
        a10 = 3 * (unsigned __int16)a4 / 5;
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a3 != 1 )
          v26 = 3 * (unsigned __int16)a3 / 5;
      }
      else
      {
        if ( a3 == 1 )
          v27 = 1;
        else
          v27 = 3 * (unsigned __int16)a3 / 5;
        v26 = v27 * (32 - dword_82A13C) / 16;
      }
      v28 = (_DWORD *)sub_4104B0(&a2);
      result = sub_4F5730(*v28, v26, a10, a5, a6, a8, v21, a7);
    }
    if ( a11 )
    {
      result = a2;
      dword_829624 = 512;
      dword_829548 = 13;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 105  sub_50CA00 ====

void sub_50CA00()
{
  byte_8295EF = 0;
  if ( (dword_82962C & 0x800) != 0 )
    dword_82962C = 1;
}

// strings: 

//==== fn 74  sub_57CC40 ====

void __stdcall sub_57CC40(char a1, int a2)
{
  int v2; // esi
  void *v3[10]; // [esp+8h] [ebp-28h] BYREF

  v2 = sub_40DFA0(v3);
  v3[9] = 0;
  sub_40FB50(&dword_7D5B18, &dword_83FEA0);
  *(_DWORD *)(sub_401740(v2) + 28) = a2;
  if ( v3[5] >= (void *)0x10 )
    operator delete(v3[0]);
}

// strings: 

//==== fn 240  sub_5481E0 ====

int __userpurge sub_5481E0@<eax>(int a1@<eax>, int a2, int a3, int a4, char a5, char a6)
{
  int v6; // ebx
  char v7; // si
  int result; // eax
  int v10; // edi
  int v11; // ebx
  bool v12; // zf
  _DWORD *v13; // eax
  _DWORD *v14; // eax
  int v15; // esi
  int v16; // ecx

  v6 = a4;
  v7 = a2;
  if ( !(unsigned __int8)sub_40FEB0(a2) )
    return nullsub_1();
  sub_40FE30(v7);
  v10 = (a1 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7E8AB8) + 28) = v10;
  v11 = (v6 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7E8AD4) + 28) = v11;
  *(_DWORD *)(sub_401740(&dword_7E8AF0) + 28) = 0;
  result = sub_401740(&dword_7E8B0C);
  v12 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = 0;
  if ( v12 )
  {
    if ( a5 )
    {
      if ( *(_DWORD *)(sub_401740(&dword_7E9ACC) + 28) )
      {
        if ( a3 == 1 )
          v15 = 1;
        else
          v15 = 3 * (unsigned __int16)a3 / 5;
      }
      else
      {
        if ( a3 == 1 )
          v16 = 1;
        else
          v16 = 3 * (unsigned __int16)a3 / 5;
        v15 = v16 * (32 - dword_82A13C) / 16;
      }
      sub_4104B0(&a2);
      result = sub_4F7340(v15, a3 & 0xFFFF0000, v10);
    }
    else
    {
      v13 = (_DWORD *)sub_4104B0(&a2);
      sub_4F81E0(*v13);
      sub_401740(&dword_7E9ACC);
      v14 = (_DWORD *)sub_4104B0(&a2);
      result = sub_4F66D0(*v14, a3 & 0xFFFF0000, v11);
    }
    if ( a6 )
    {
      dword_829624 = 512;
      dword_829548 = 6;
      dword_829544 = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 361  sub_5881A0 ====

BOOL __usercall sub_5881A0@<eax>(char a1@<al>)
{
  return (unsigned __int8)sub_40FFB0(a1) != 0;
}

// strings: 

//==== fn 80  sub_57CB70 ====

void *__fastcall sub_57CB70(int a1, int a2, char a3)
{
  void *result; // eax

  result = dword_83A610;
  *((_DWORD *)dword_83A610 + a2) = a1;
  if ( a3 )
    return (void *)sub_57D340();
  return result;
}

// strings: sub_57D340: pwC | sub_57D340: Save\Config.dat | sub_57D340: pwC | sub_57D340: pwC

//==== fn 195  sub_50FE90 ====

int __thiscall sub_50FE90(void *this, int a2, int a3, int a4, char a5)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51EE90(this, a4, 0);
  if ( !byte_8295ED )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 15;
    }
  }
  return result;
}

// strings: 

//==== fn 196  sub_50FE40 ====

int __thiscall sub_50FE40(void *this, int a2, int a3, char a4)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51EE90(this, 0, a3);
  if ( !byte_8295ED )
  {
    if ( a4 )
    {
      dword_829624 = 128;
      dword_829550 = 15;
    }
  }
  return result;
}

// strings: 

//==== fn 65  sub_58F320 ====

int __stdcall sub_58F320(int a1, void *a2, void *a3, void *a4, void *a5, int a6, unsigned int a7, int a8)
{
  int v8; // esi
  int v9; // esi
  int v10; // eax
  int v11; // eax
  int v12; // esi
  int v13; // esi
  int v14; // esi
  int v16; // [esp+10h] [ebp-30h] BYREF
  void *v17[4]; // [esp+14h] [ebp-2Ch] BYREF
  int v18; // [esp+24h] [ebp-1Ch]
  unsigned int v19; // [esp+28h] [ebp-18h]
  int v20; // [esp+2Ch] [ebp-14h]
  int v21; // [esp+30h] [ebp-10h]
  int v22; // [esp+3Ch] [ebp-4h]

  v8 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28) + 1;
  *(_DWORD *)(sub_401740(&dword_7E4640) + 28) = v8;
  v21 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28);
  v9 = sub_40DFA0(v17);
  v22 = 0;
  v10 = sub_40FB50(&dword_7E4624, &dword_83FEA0);
  v11 = sub_40FB50(v9, v10 + 132);
  v22 = -1;
  v12 = v11;
  if ( v19 >= 0x10 )
    operator delete(v17[0]);
  v18 = 0;
  LOBYTE(v17[0]) = 0;
  v19 = 15;
  sub_414460(v12 + 36);
  sub_4144F0(v12 + 68);
  sub_4145A0(v12 + 132);
  v13 = *(_DWORD *)(sub_401740(&dword_7E4774) + 28);
  *(_DWORD *)(sub_401740(&dword_7E4774) + 28) = v13;
  v14 = *((_DWORD *)dword_829904 + 353);
  *(_DWORD *)(sub_401740(&dword_7E4790) + 28) = v14;
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    v22 = 1;
    sub_559FB0();
    atexit(sub_636A00);
    v22 = -1;
  }
  sub_55C150();
  v17[1] = a3;
  v16 = a1;
  v17[0] = a2;
  v18 = a6;
  v17[2] = a4;
  v17[3] = a5;
  v19 = a7;
  v20 = a8;
  return sub_4E4600(&v16);
}

// strings: 

//==== fn 4  sub_569B20 ====

int __usercall sub_569B20@<eax>(int a1@<esi>)
{
  int v2; // eax

  if ( a1 <= 0 )
    return 0;
  v2 = sub_40CBF0(dword_83D1F4);
  return sub_56FC60(v2 % a1);
}

// strings: 

//==== fn 319  sub_588B20 ====

int __userpurge sub_588B20@<eax>(int a1@<eax>, char a2, int a3, int a4, char a5)
{
  char v5; // di
  int result; // eax
  int v8; // edi
  int v9; // eax
  int v10; // ecx
  int v11; // esi
  bool v12; // zf
  _DWORD *v13; // eax
  _DWORD *v14; // eax
  int v15; // ebx

  v5 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v5);
  if ( a3 == 1 )
    v8 = 1;
  else
    v8 = 3 * (unsigned __int16)a3 / 5;
  v9 = sub_401740(&dword_7DDC7C);
  v10 = a4;
  *(_DWORD *)(v9 + 28) = v8;
  *(_DWORD *)(sub_401740(&dword_7DDC98) + 28) = (v10 << 8) / 100;
  v11 = (a1 << 8) / 100;
  result = sub_401740(&dword_7DDCB4);
  v12 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v11;
  if ( v12 )
  {
    if ( a5 )
    {
      if ( a3 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      return sub_4F6120(v15, v11);
    }
    else
    {
      v13 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v13);
      v14 = (_DWORD *)sub_410590(&a2);
      return sub_4F5640(*v14, v11, 0);
    }
  }
  return result;
}

// strings: 

//==== fn 197  sub_50FDF0 ====

int __thiscall sub_50FDF0(void *this, int a2, int a3, char a4)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51EC80(this, a3);
  if ( !byte_8295ED )
  {
    if ( a4 )
    {
      dword_829624 = 128;
      dword_829550 = 16;
    }
  }
  return result;
}

// strings: 

//==== fn 312  sub_589600 ====

int __userpurge sub_589600@<eax>(int a1@<eax>, int a2, int a3, int a4, int a5, char a6, char a7)
{
  int v7; // ebx
  char v8; // di
  int result; // eax
  int v11; // eax
  int v12; // eax
  bool v13; // zf
  _DWORD *v14; // eax
  int v15; // edi
  _DWORD *v16; // eax
  int v17; // edi

  v7 = a5;
  v8 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v8);
  *(_DWORD *)(sub_401740(&dword_7DDABC) + 28) = 0;
  v11 = sub_401740(&dword_7DDB2C);
  *(_DWORD *)(v11 + 28) = a3;
  v12 = sub_401740(&dword_7DDB48);
  *(_DWORD *)(v12 + 28) = a4;
  result = sub_401740(&dword_7DDB64);
  v13 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v7;
  if ( v13 )
  {
    if ( a6 )
    {
      if ( a1 == 1 )
        v17 = 1;
      else
        v17 = 3 * (unsigned __int16)a1 / 5;
      sub_410590(&a2);
      result = sub_4F63D0(v17, a1 & 0xFFFF0000, 0, a3, a4);
    }
    else
    {
      v14 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v14);
      if ( a1 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)a1 / 5;
      v16 = (_DWORD *)sub_410590(&a2);
      result = sub_4F5B60(*v16, v15, 0, a4, v7);
    }
    if ( a7 )
    {
      result = a2;
      dword_829624 = 0x80000;
      dword_829540 = 12;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 88  sub_5901C0 ====

int __fastcall sub_5901C0(int a1, int a2, int a3, int a4, void *a5, unsigned __int8 a6)
{
  _DWORD *v8; // eax
  int v9; // esi
  int v10; // edx
  int v12; // esi
  int v13; // eax
  bool v14; // zf
  void *v15; // eax

  if ( byte_8295EC && dword_83A528 && (v8 = (_DWORD *)sub_410C70(), dword_829558 < (unsigned int)((v8[1] - *v8) >> 2)) )
  {
    v9 = dword_829558;
    v10 = *(_DWORD *)sub_410C70();
    ++dword_829558;
    return *(_DWORD *)(v10 + 4 * v9);
  }
  else
  {
    if ( *(_DWORD *)(a2 + 16) )
    {
      sub_40B1A0(&dword_7E7F04, &dword_83FE60);
      sub_401D30(a2, 0, -1);
    }
    else
    {
      sub_40CEC0();
    }
    *(_DWORD *)(sub_401740(&dword_7E816C) + 28) = a3;
    *(_DWORD *)(sub_401740(&dword_7E7DEC) + 28) = (unsigned __int8)a5;
    *(_DWORD *)(sub_401740(&dword_7E7ECC) + 28) = a4;
    if ( a1 == 1 )
      v12 = 1;
    else
      v12 = 3 * (unsigned __int16)a1 / 5;
    *(_DWORD *)(sub_401740(&dword_7E7EB0) + 28) = v12;
    v13 = sub_401740(&dword_7E7EE8);
    v14 = byte_8295ED == 0;
    *(_DWORD *)(v13 + 28) = a6;
    dword_829624 = 0x10000;
    if ( v14 )
    {
      v15 = operator new(0x1B8u);
      if ( v15 )
        sub_585E90(v15);
      sub_413340();
      sub_4109D0();
      if ( (dword_828D8C & 1) == 0 )
      {
        dword_828D8C |= 1u;
        dword_828D90 = 0;
        dword_828D9C = 0;
        byte_828DA0 = 0;
        atexit(nullsub_4);
      }
      sub_523100(&dword_828D90);
      dword_82962C = 1;
      if ( a6 )
      {
        if ( (dword_829478 & 1) == 0 )
        {
          dword_829478 |= 1u;
          sub_559FB0();
          atexit(sub_636A00);
        }
        sub_5564A0(0, -1, 1);
      }
    }
    return 0;
  }
}

// strings: sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_5564A0: %sSave\Save%03d.dat | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 1  sub_569D60 ====

int __thiscall sub_569D60(void *this)
{
  sub_58F8D0(this);
  sub_401250();
  sub_402900();
  sub_402680();
  return sub_402B90();
}

// strings: 

//==== fn 15  sub_58DA00 ====

void __stdcall sub_58DA00(void *a1, int a2, int a3, int a4, int a5, unsigned int a6, int a7)
{
  sub_40B1A0(&dword_7D921C, &dword_83FE60);
  sub_401D30(&a1, 0, -1);
  *(_DWORD *)(sub_401740(&dword_7D90CC) + 28) = 1;
  if ( a6 >= 0x10 )
    operator delete(a1);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 21  sub_58EA10 ====

int __stdcall sub_58EA10(int a1, void *a2)
{
  int result; // eax
  void *v3; // eax
  void *v4; // eax
  int v5; // eax
  int v6; // esi
  void *v7; // eax
  int v8; // eax
  int v9; // esi
  void *v10; // eax
  void *v11; // eax
  int v12; // [esp+Ch] [ebp-2Ch] BYREF
  int v13; // [esp+10h] [ebp-28h]
  int v14; // [esp+14h] [ebp-24h]
  int v15; // [esp+18h] [ebp-20h]
  int v16; // [esp+1Ch] [ebp-1Ch]
  int v17; // [esp+20h] [ebp-18h]
  int v18; // [esp+24h] [ebp-14h]
  int v19; // [esp+28h] [ebp-10h]
  int v20; // [esp+34h] [ebp-4h]

  dword_829684 = (unsigned __int8)a2 & 1;
  dword_829688 = ((unsigned __int8)a2 >> 1) & 1;
  dword_829694 = ((unsigned __int8)a2 >> 4) & 1;
  result = a1 - 1;
  dword_82968C = ((unsigned __int8)a2 >> 2) & 1;
  dword_829690 = ((unsigned __int8)a2 >> 3) & 1;
  switch ( a1 )
  {
    case 1:
      v3 = operator new(0x310u);
      v20 = 0;
      if ( v3 )
        sub_53C420((int)v3, (char *)0x1000);
      goto LABEL_26;
    case 2:
      v4 = operator new(0x310u);
      v20 = 1;
      if ( v4 )
        sub_53C420((int)v4, (char *)0x2000);
      goto LABEL_26;
    case 4:
      if ( dword_83FF68 )
      {
        if ( (char *)dword_83FF70 != dword_83FF64 )
        {
          v5 = *(_DWORD *)dword_83FF70;
          dword_83FF70 = v5;
          if ( (char *)v5 != dword_83FF64 )
          {
            v6 = *(_DWORD *)(*(_DWORD *)(v5 + 8) + 284);
            if ( v6 >= 0 )
            {
              v13 = 99999;
              v14 = 99999;
              v15 = 99999;
              v16 = 99999;
              v17 = 99999;
              v18 = 99999;
              v19 = 99999;
              if ( (dword_829478 & 1) == 0 )
              {
                dword_829478 |= 1u;
                sub_559FB0();
                atexit(sub_636A00);
                v20 = -1;
              }
              sub_55C1C0(&dword_82947C, &dword_83AA04, dword_83AA20, 0);
              v12 = *((_DWORD *)dword_83BD58 + v6);
              return sub_4E4600(&v12);
            }
          }
        }
      }
      v7 = operator new(0x310u);
      v20 = 3;
      if ( v7 )
        sub_53C420((int)v7, (char *)0x4000);
      goto LABEL_26;
    case 8:
      if ( !dword_83FF68
        || (char *)dword_83FF70 == dword_83FF64
        || (v8 = *(_DWORD *)dword_83FF70, dword_83FF70 = v8, (char *)v8 == dword_83FF64)
        || (v9 = *(_DWORD *)(*(_DWORD *)(v8 + 8) + 284), v9 < 0) )
      {
        v10 = operator new(0x310u);
        v20 = 5;
        if ( v10 )
          sub_53C420((int)v10, (char *)0x8000);
LABEL_26:
        sub_413340();
        result = sub_42CC80();
        dword_829624 = 0x200000;
      }
      else
      {
        v13 = 99999;
        v14 = 99999;
        v15 = 99999;
        v16 = 99999;
        v17 = 99999;
        v18 = 99999;
        v19 = 99999;
        if ( (dword_829478 & 1) == 0 )
        {
          dword_829478 |= 1u;
          sub_559FB0();
          atexit(sub_636A00);
          v20 = -1;
        }
        sub_55C1C0(&dword_82947C, &dword_83AA24, dword_83AA40, 0);
        v12 = *((_DWORD *)dword_83BD68 + v9);
        return sub_4E4600(&v12);
      }
      return result;
    case 16:
      v11 = operator new(0x310u);
      v20 = 6;
      if ( v11 )
        sub_53C420((int)v11, (char *)0x10000);
      goto LABEL_26;
    default:
      return result;
  }
}

// strings: sub_53C420: list<T> too long | sub_55C1C0: bin | sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation

//==== fn 198  sub_50FDA0 ====

int __stdcall sub_50FDA0(int a1, char a2)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51EB90();
  if ( !byte_8295ED )
  {
    if ( a2 )
    {
      dword_829624 = 128;
      dword_829550 = 17;
    }
  }
  return result;
}

// strings: 

//==== fn 421  sub_50C1A0 ====

int sub_50C1A0()
{
  int result; // eax

  if ( dword_83D234 )
    return (*(int (__thiscall **)(int))(*(_DWORD *)dword_83D234 + 16))(dword_83D234);
  return result;
}

// strings: 

//==== fn 393  sub_56EBC0 ====

void __userpurge sub_56EBC0(int a1@<esi>, int a2, int a3, int a4, void *a5)
{
  void *v5; // eax

  if ( !dword_829618 )
  {
    v5 = operator new(0x548u);
    if ( v5 )
      sub_54E480(v5, -1, a2, 0, a1, a1, a3, a4, a5, 1);
    sub_413340();
    if ( (_BYTE)a5 )
      dword_829624 = 1024;
  }
}

// strings: sub_54E480: ogg | sub_54E480: wav | sub_413340: list<T> too long | ??2@YAPAXI@Z: bad allocation

//==== fn 2  sub_569C50 ====

void __stdcall sub_569C50(char a1)
{
  int v1; // eax
  int v2; // [esp-8h] [ebp-1Ch]

  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
  }
  sub_55B1F0(&dword_82947C);
  if ( a1
    && !byte_82956E
    && dword_83A974
    && (v2 = dword_83A980, v1 = sub_4085B0(), (unsigned __int8)sub_55C1C0(v1, &dword_83A964, v2, 0)) )
  {
    dword_829624 = 2;
    dword_82962C = 1;
    byte_82956E = 1;
  }
  else
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    sub_551D10(&dword_82947C, 0, 1);
    PostQuitMessage(0);
  }
}

// strings: sub_55C1C0: bin | sub_55B1F0: pwC | sub_55B1F0: Save\Script.dat | sub_55B1F0: pwC | sub_55B1F0: pwC | sub_551D10: list<T> too long | sub_551D10: list<T> too long

//==== fn 64  sub_58F4C0 ====

int __stdcall sub_58F4C0(
        int a1,
        int a2,
        int a3,
        void *a4,
        void *a5,
        void *a6,
        void *a7,
        int a8,
        unsigned int a9,
        int a10)
{
  int v10; // esi
  int v11; // esi
  int v12; // eax
  int v13; // eax
  int v14; // esi
  int v15; // ebx
  int v16; // ebx
  int v17; // ebx
  int v18; // eax
  void *v20; // [esp-8h] [ebp-48h]
  int v21; // [esp+10h] [ebp-30h] BYREF
  void *v22[4]; // [esp+14h] [ebp-2Ch] BYREF
  int v23; // [esp+24h] [ebp-1Ch]
  unsigned int v24; // [esp+28h] [ebp-18h]
  int v25; // [esp+2Ch] [ebp-14h]
  int v26; // [esp+30h] [ebp-10h]
  int v27; // [esp+3Ch] [ebp-4h]

  v10 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28) + 1;
  *(_DWORD *)(sub_401740(&dword_7E4640) + 28) = v10;
  v26 = *(_DWORD *)(sub_401740(&dword_7E4640) + 28);
  v11 = sub_40DFA0(v22);
  v27 = 0;
  v12 = sub_40FB50(&dword_7E4624, &dword_83FEA0);
  v13 = sub_40FB50(v11, v12 + 132);
  v27 = -1;
  v14 = v13 + 28;
  if ( v24 >= 0x10 )
    operator delete(v22[0]);
  v23 = 0;
  v24 = 15;
  LOBYTE(v22[0]) = 0;
  sub_414460(v14 + 8);
  sub_4144F0(v14 + 40);
  sub_4145A0(v14 + 104);
  v15 = sub_40B1A0(&dword_7E45B4, &dword_83FE60) + 28;
  sub_40B1A0(&dword_7E2C70, v14 + 40);
  sub_401D30(v15, 0, -1);
  v16 = *(_DWORD *)(sub_401740(&dword_7E4774) + 28);
  *(_DWORD *)(sub_401740(&dword_7E4774) + 28) = v16;
  v17 = *((_DWORD *)dword_829904 + 353);
  v18 = sub_401740(&dword_7E4790);
  v20 = dword_829904;
  *(_DWORD *)(v18 + 28) = v17;
  sub_4E8150(v20, v14);
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    v27 = 1;
    sub_559FB0();
    atexit(sub_636A00);
    v27 = -1;
  }
  sub_55B1F0(&dword_82947C);
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    v27 = 2;
    sub_559FB0();
    atexit(sub_636A00);
    v27 = -1;
  }
  sub_55C1C0(&dword_82947C, a1, a2, 0);
  v21 = a3;
  v22[1] = a5;
  v22[0] = a4;
  v22[2] = a6;
  v23 = a8;
  v22[3] = a7;
  v24 = a9;
  v25 = a10;
  return sub_4E4600(&v21);
}

// strings: sub_55C1C0: bin | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 182  sub_510340 ====

int __thiscall sub_510340(void *this, int a2, int a3, int a4, char a5)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_520910(this, a4);
  if ( !byte_8295ED )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 3;
    }
  }
  return result;
}

// strings: 

//==== fn 310  sub_5898C0 ====

int __userpurge sub_5898C0@<eax>(int a1@<eax>, int a2, int a3, int a4, int a5, char a6, char a7)
{
  int v7; // ebx
  char v8; // di
  int result; // eax
  int v11; // eax
  int v12; // eax
  bool v13; // zf
  _DWORD *v14; // eax
  int v15; // edi
  _DWORD *v16; // eax
  int v17; // edi

  v7 = a5;
  v8 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v8);
  *(_DWORD *)(sub_401740(&dword_7DDABC) + 28) = 0;
  v11 = sub_401740(&dword_7DDAD8);
  *(_DWORD *)(v11 + 28) = a3;
  v12 = sub_401740(&dword_7DDAF4);
  *(_DWORD *)(v12 + 28) = a4;
  result = sub_401740(&dword_7DDB10);
  v13 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v7;
  if ( v13 )
  {
    if ( a6 )
    {
      if ( a1 == 1 )
        v17 = 1;
      else
        v17 = 3 * (unsigned __int16)a1 / 5;
      sub_410590(&a2);
      result = sub_4F6460(v17, a1 & 0xFFFF0000, 0, a3, a4);
    }
    else
    {
      v14 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v14);
      if ( a1 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)a1 / 5;
      v16 = (_DWORD *)sub_410590(&a2);
      result = sub_4F5C60(*v16, v15, 0, a4, v7);
    }
    if ( a7 )
    {
      result = a2;
      dword_829624 = 0x80000;
      dword_829540 = 11;
      dword_82953C = a2;
    }
  }
  return result;
}

// strings: 

//==== fn 420  sub_50C1D0 ====

void __stdcall sub_50C1D0(int a1)
{
  int *v1; // eax
  int v2; // ecx
  int v3; // edx
  volatile signed __int32 *v4; // esi
  volatile signed __int32 *v5; // esi
  int v6; // ecx
  int *v7; // eax
  int v8; // ecx
  int v9; // edx
  volatile signed __int32 *v10; // esi
  volatile signed __int32 *v11; // esi
  void *v12[4]; // [esp+Ch] [ebp-50h] BYREF
  int v13; // [esp+1Ch] [ebp-40h]
  unsigned int v14; // [esp+20h] [ebp-3Ch]
  void *v15[5]; // [esp+28h] [ebp-34h] BYREF
  unsigned int v16; // [esp+3Ch] [ebp-20h]
  volatile signed __int32 *v17; // [esp+48h] [ebp-14h]
  int v18; // [esp+58h] [ebp-4h]

  v16 = 15;
  v15[4] = 0;
  LOBYTE(v15[0]) = 0;
  v18 = 1;
  v14 = 15;
  v13 = 0;
  LOBYTE(v12[0]) = 0;
  sub_402130(&off_757258, 3u);
  sub_40C610(v15, v12);
  LOBYTE(v18) = 0;
  if ( v14 >= 0x10 )
    operator delete(v12[0]);
  v1 = (int *)sub_40DBF0((void *)0xA, v15);
  LOBYTE(v18) = 2;
  v2 = *v1;
  v3 = v1[1];
  v1[1] = 0;
  *v1 = 0;
  v4 = (volatile signed __int32 *)dword_83D238;
  dword_83D234 = v2;
  dword_83D238 = v3;
  if ( v4 )
  {
    if ( !_InterlockedExchangeAdd(v4 + 1, 0xFFFFFFFF) )
    {
      (*(void (__thiscall **)(volatile signed __int32 *))(*v4 + 4))(v4);
      if ( !_InterlockedExchangeAdd(v4 + 2, 0xFFFFFFFF) )
        (*(void (__thiscall **)(volatile signed __int32 *))(*v4 + 8))(v4);
    }
  }
  LOBYTE(v18) = 0;
  v5 = v17;
  if ( v17 )
  {
    if ( !_InterlockedExchangeAdd(v17 + 1, 0xFFFFFFFF) )
    {
      (*(void (__thiscall **)(volatile signed __int32 *))(*v5 + 4))(v5);
      if ( !_InterlockedExchangeAdd(v5 + 2, 0xFFFFFFFF) )
        (*(void (__thiscall **)(volatile signed __int32 *))(*v5 + 8))(v5);
    }
  }
  v6 = dword_83D234;
  if ( dword_83D234 )
    goto LABEL_23;
  v14 = 15;
  v13 = 0;
  LOBYTE(v12[0]) = 0;
  sub_402130(&off_75725C, 3u);
  LOBYTE(v18) = 3;
  sub_40C610(v15, v12);
  LOBYTE(v18) = 0;
  if ( v14 >= 0x10 )
    operator delete(v12[0]);
  v7 = (int *)sub_40DBF0((void *)0xA, v15);
  LOBYTE(v18) = 4;
  v8 = *v7;
  v9 = v7[1];
  v7[1] = 0;
  *v7 = 0;
  v10 = (volatile signed __int32 *)dword_83D238;
  dword_83D234 = v8;
  dword_83D238 = v9;
  if ( v10 )
  {
    if ( !_InterlockedExchangeAdd(v10 + 1, 0xFFFFFFFF) )
    {
      (*(void (__thiscall **)(volatile signed __int32 *))(*v10 + 4))(v10);
      if ( !_InterlockedExchangeAdd(v10 + 2, 0xFFFFFFFF) )
        (*(void (__thiscall **)(volatile signed __int32 *))(*v10 + 8))(v10);
    }
  }
  LOBYTE(v18) = 0;
  v11 = v17;
  if ( v17 )
  {
    if ( !_InterlockedExchangeAdd(v17 + 1, 0xFFFFFFFF) )
    {
      (*(void (__thiscall **)(volatile signed __int32 *))(*v11 + 4))(v11);
      if ( !_InterlockedExchangeAdd(v11 + 2, 0xFFFFFFFF) )
        (*(void (__thiscall **)(volatile signed __int32 *))(*v11 + 8))(v11);
    }
  }
  v6 = dword_83D234;
  if ( dword_83D234 )
  {
LABEL_23:
    (*(void (__thiscall **)(int, int))(*(_DWORD *)v6 + 28))(v6, (dword_82A224 << 8) / 32);
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D234 + 8))(dword_83D234);
  }
  if ( v16 >= 0x10 )
    operator delete(v15[0]);
}

// strings: ogg | wav | sub_402130: string too long

//==== fn 192  sub_50FFB0 ====

int __stdcall sub_50FFB0(int a1, char a2)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51F3D0();
  if ( !byte_8295ED )
  {
    if ( a2 )
    {
      dword_829624 = 128;
      dword_829550 = 13;
    }
  }
  return result;
}

// strings: 

//==== fn 110  sub_50BD10 ====

int sub_50BD10()
{
  int result; // eax

  *(_DWORD *)(sub_401740(&dword_7ED550) + 28) = 0;
  result = sub_414BC0();
  if ( !byte_8295ED )
  {
    result = 1;
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      result = atexit(sub_636A00);
    }
    if ( dword_83D488 )
      return (*(int (__thiscall **)(int))(*(_DWORD *)dword_83D488 + 48))(dword_83D488);
  }
  return result;
}

// strings: 

//==== fn 365  sub_590600 ====

void __stdcall sub_590600(int a1)
{
  void *v1; // esi
  _DWORD **v2; // eax
  _DWORD *v3; // eax
  void *v4[5]; // [esp+Ch] [ebp-28h] BYREF
  unsigned int v5; // [esp+20h] [ebp-14h]
  int v6; // [esp+30h] [ebp-4h]

  if ( a1 >= 0 )
  {
    sub_40DFA0(v4);
    v6 = 0;
    sub_40FB50(&dword_7E0DB4, &dword_83FEA0);
    sub_414400();
    v6 = -1;
    if ( v5 >= 0x10 )
      operator delete(v4[0]);
    v5 = 15;
    v4[4] = 0;
    LOBYTE(v4[0]) = 0;
    if ( !byte_8295ED )
    {
      if ( *(_DWORD *)sub_410670(&a1) )
      {
        v3 = (_DWORD *)sub_410670(&a1);
        (*(void (__thiscall **)(_DWORD))(*(_DWORD *)*v3 + 48))(*v3);
      }
      else
      {
        nullsub_1();
      }
    }
  }
  else
  {
    sub_414400();
    if ( !byte_8295ED )
    {
      v1 = dword_83D50C;
      v2 = *(_DWORD ***)dword_83D50C;
      a1 = (int)v2;
      if ( v2 != dword_83D50C )
      {
        do
        {
          if ( v2[4] )
          {
            (*(void (__thiscall **)(_DWORD *))(*v2[4] + 48))(v2[4]);
            v1 = dword_83D50C;
          }
          sub_4132D0();
          v2 = (_DWORD **)a1;
        }
        while ( (void *)a1 != v1 );
      }
    }
  }
}

// strings: 

//==== fn 391  sub_511340 ====

int __userpurge sub_511340@<eax>(int result@<eax>, char a2)
{
  if ( result > 0 )
  {
    if ( a2 )
      dword_829570 += result;
    else
      dword_829570 = result;
    dword_829624 = 4096;
  }
  else
  {
    dword_829570 = -1;
    dword_829624 = 4096;
  }
  return result;
}

// strings: 

//==== fn 0  sub_56A160 ====

char __thiscall sub_56A160(_DWORD *this, int *a2)
{
  const CHAR *v4; // ecx
  const CHAR *v5; // eax
  char **v6; // esi
  int *v7; // eax
  int v8; // eax
  int *v9; // eax
  int *v10; // eax
  int *v11; // eax
  int *v12; // eax
  _DWORD *v13; // eax
  _DWORD *v14; // esi
  int *v15; // eax
  void *v16; // eax
  int v17; // edi
  int v18; // esi
  int v19; // ebx
  int v20; // eax
  int v21; // ecx
  char v22; // al
  int v23; // edi
  int *v24; // ecx
  int v25; // esi
  _DWORD **v26; // eax
  int v27; // esi
  int *v28; // ebx
  int v29; // eax
  int v30; // ecx
  int *v31; // eax
  int *v32; // edi
  int v33; // esi
  int v34; // ebx
  int v35; // eax
  int v36; // ecx
  BOOL v37; // ecx
  int v38; // esi
  int v39; // edi
  _DWORD *v40; // eax
  int v41; // edi
  int v42; // eax
  int v43; // ecx
  int v44; // [esp-8h] [ebp-2Ch]
  int v45; // [esp-8h] [ebp-2Ch]
  int v46; // [esp-8h] [ebp-2Ch]
  int v47; // [esp-8h] [ebp-2Ch]
  void *v48; // [esp+10h] [ebp-14h] BYREF
  int v49; // [esp+14h] [ebp-10h]
  int v50; // [esp+20h] [ebp-4h]

  if ( !this[4] )
    return 0;
  sub_40B1A0(&dword_7EBBB8, &dword_83FE60);
  sub_401D30(this, 0, -1);
  v4 = (unsigned int)a2[361] < 0x10 ? (const CHAR *)(a2 + 356) : (const CHAR *)a2[356];
  v5 = this[5] < 0x10u ? (const CHAR *)this : (const CHAR *)*this;
  if ( !lstrcmpiA(v5, v4) )
    return 0;
  sub_401D30(this, 0, -1);
  if ( (dword_8294B8 & 1) == 0 )
  {
    dword_8294B8 |= 1u;
    sub_517B90();
    atexit(sub_63CF80);
  }
  sub_5181C0();
  if ( dword_83D5F0 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D5F0 + 48))(dword_83D5F0);
  if ( dword_83D608 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D608 + 48))(dword_83D608);
  if ( dword_83D610 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D610 + 48))(dword_83D610);
  if ( dword_83D618 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D618 + 48))(dword_83D618);
  if ( dword_83D650 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D650 + 48))(dword_83D650);
  if ( dword_83D5F8 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D5F8 + 48))(dword_83D5F8);
  v6 = &dword_83D548;
  do
  {
    if ( *v6 )
      (*(void (__thiscall **)(char *))(*(_DWORD *)*v6 + 48))(*v6);
    v6 += 2;
  }
  while ( (int)v6 < (int)&dword_83D5E8 );
  if ( dword_83D810 )
    (*(void (__thiscall **)(int))(*(_DWORD *)dword_83D810 + 48))(dword_83D810);
  sub_537AF0();
  sub_4F1330();
  sub_514E80(this);
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    dword_829480 = 0;
    dword_82947C = (void *)sub_40C180();
    *(_DWORD *)dword_82947C = dword_82947C;
    *((_DWORD *)dword_82947C + 1) = dword_82947C;
    dword_829488 = 0;
    dword_8294A0 = 15;
    dword_82949C = 0;
    LOBYTE(dword_82948C) = 0;
    atexit(sub_636A00);
    v50 = -1;
  }
  sub_51C4F0();
  if ( !dword_829918 && dword_82A0F8 )
  {
    v7 = (int *)operator new(0x34u);
    a2 = v7;
    v50 = 1;
    if ( v7 )
      v8 = sub_57E0F0(v7);
    else
      v8 = 0;
    v50 = -1;
    dword_829918 = v8;
  }
  if ( !dword_83D5F0 )
  {
    v9 = (int *)operator new(0x47Cu);
    a2 = v9;
    v50 = 2;
    if ( v9 )
      sub_5688D0(v9);
    v50 = -1;
    sub_413340();
    sub_42D160();
  }
  if ( !dword_83D608 )
  {
    v10 = (int *)operator new(0x47Cu);
    a2 = v10;
    v50 = 3;
    if ( v10 )
      sub_568CA0(v10);
    v50 = -1;
    sub_413340();
    sub_42D240();
  }
  if ( !dword_83D610 )
  {
    v11 = (int *)operator new(0x47Cu);
    a2 = v11;
    v50 = 4;
    if ( v11 )
      sub_567850(v11);
    v50 = -1;
    sub_413340();
    sub_42D2B0();
  }
  if ( !dword_83D618 )
  {
    v12 = (int *)operator new(0x47Cu);
    a2 = v12;
    v50 = 5;
    if ( v12 )
      sub_568160(v12);
    v50 = -1;
    sub_413340();
    sub_42D320();
  }
  if ( !dword_83D650 )
  {
    v13 = operator new(0x1A4u);
    v14 = v13;
    a2 = v13;
    v50 = 6;
    if ( v13 )
    {
      sub_53EDA0(v13);
      *v14 = &CSaveMenuManager::`vftable';
      v14[103] = -1;
      v14[104] = dword_829B34;
    }
    v50 = -1;
    sub_413340();
    sub_42D390();
    sub_42D400();
    sub_42D400();
  }
  if ( !dword_83D5F8 )
  {
    v15 = (int *)operator new(0x47Cu);
    a2 = v15;
    v50 = 7;
    if ( v15 )
      sub_567CF0(v15);
    v50 = -1;
    sub_413340();
    sub_42D1D0();
  }
  v49 = 0;
  if ( dword_83B79C > 0 )
  {
    a2 = (int *)&dword_83D548;
    do
    {
      if ( !*a2 )
      {
        v16 = operator new(0x680u);
        v48 = v16;
        v50 = 8;
        if ( v16 )
          v17 = sub_5413F0(v16, v49);
        else
          v17 = 0;
        v50 = -1;
        v18 = dword_829928;
        v19 = *(_DWORD *)(dword_829928 + 52);
        v44 = *(_DWORD *)(v19 + 4);
        v48 = (void *)v17;
        v20 = sub_406B40((char *)v19, v44, (int)&v48);
        v21 = *(_DWORD *)(v18 + 56);
        if ( v21 == 1073741822 )
          goto LABEL_81;
        *(_DWORD *)(v18 + 56) = v21 + 1;
        *(_DWORD *)(v19 + 4) = v20;
        **(_DWORD **)(v20 + 4) = v20;
        v22 = *(_BYTE *)(v17 + 408);
        *(_DWORD *)(v17 + 400) = *(_DWORD *)(*(_DWORD *)(v18 + 52) + 4);
        v23 = v22 != 0 ? 0 : v17;
        v24 = a2;
        v25 = *a2;
        if ( *a2 )
        {
          v26 = (_DWORD **)a2[1];
          if ( v26 != *(_DWORD ***)(v25 + 380) )
          {
            *v26[1] = *v26;
            (*v26)[1] = v26[1];
            operator delete(v26);
            v24 = a2;
            --*(_DWORD *)(v25 + 384);
          }
        }
        *v24 = v23;
        if ( v23 )
        {
          v27 = *(_DWORD *)(v23 + 380);
          v28 = a2;
          v45 = *(_DWORD *)(v27 + 4);
          v48 = a2;
          v29 = sub_406B40((char *)v27, v45, (int)&v48);
          v30 = *(_DWORD *)(v23 + 384);
          if ( v30 == 1073741822 )
            goto LABEL_81;
          *(_DWORD *)(v23 + 384) = v30 + 1;
          *(_DWORD *)(v27 + 4) = v29;
          **(_DWORD **)(v29 + 4) = v29;
          v28[1] = *(_DWORD *)(v27 + 4);
        }
      }
      a2 += 2;
      ++v49;
    }

// strings: list<T> too long | list<T> too long | sub_514E80: Config.pac | sub_514E80: .pac | sub_514E80: config | sub_514E80: pwC | sub_517B90:  *D | sub_517B90:  kA | sub_568CA0: `m@ | sub_568CA0: list<T> too long | sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 53  sub_50C980 ====

int sub_50C980()
{
  return (*(int (__thiscall **)(int))(*(_DWORD *)dword_83D468 + 16))(dword_83D468);
}

// strings: 

//==== fn 422  sub_50C180 ====

void sub_50C180()
{
  if ( !byte_8295ED )
    dword_829624 = 0x1000000;
}

// strings: 

//==== fn 9  sub_569D80 ====

void __stdcall sub_569D80(int a1, int a2, int a3, int a4, int a5, int a6)
{
  int v6; // ebx
  int v7; // ebx
  int v8; // ebx
  int v9; // ebx
  int v10; // ebx
  int v11; // ebx
  void *v12[7]; // [esp+Ch] [ebp-54h] BYREF
  void *v13[5]; // [esp+28h] [ebp-38h] BYREF
  unsigned int v14; // [esp+3Ch] [ebp-24h]
  struct _SYSTEMTIME SystemTime; // [esp+44h] [ebp-1Ch] BYREF
  int v16; // [esp+5Ch] [ebp-4h]
  int v17; // [esp+68h] [ebp+8h]
  int v18; // [esp+68h] [ebp+8h]
  int v19; // [esp+68h] [ebp+8h]
  int v20; // [esp+68h] [ebp+8h]
  int v21; // [esp+68h] [ebp+8h]
  int v22; // [esp+68h] [ebp+8h]

  GetLocalTime(&SystemTime);
  if ( a1 >= 0 )
  {
    v6 = sub_40DFA0(v13);
    v16 = 0;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v17 = sub_56FC60(SystemTime.wYear);
    *(_DWORD *)(sub_401740(v6) + 28) = v17;
    v16 = -1;
    if ( v14 >= 0x10 )
      operator delete(v13[0]);
  }
  if ( a2 >= 0 )
  {
    v7 = sub_40DFA0(v13);
    v16 = 1;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v18 = sub_56FC60(SystemTime.wMonth);
    *(_DWORD *)(sub_401740(v7) + 28) = v18;
    v16 = -1;
    if ( v14 >= 0x10 )
      operator delete(v13[0]);
  }
  if ( a3 >= 0 )
  {
    v8 = sub_40DFA0(v13);
    v16 = 2;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v19 = sub_56FC60(SystemTime.wDay);
    *(_DWORD *)(sub_401740(v8) + 28) = v19;
    v16 = -1;
    if ( v14 >= 0x10 )
      operator delete(v13[0]);
  }
  if ( a4 >= 0 )
  {
    v9 = sub_40DFA0(v13);
    v16 = 3;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v20 = sub_56FC60(SystemTime.wHour);
    *(_DWORD *)(sub_401740(v9) + 28) = v20;
    v16 = -1;
    if ( v14 >= 0x10 )
      operator delete(v13[0]);
  }
  if ( a5 >= 0 )
  {
    v10 = sub_40DFA0(v13);
    v16 = 4;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v21 = sub_56FC60(SystemTime.wMinute);
    *(_DWORD *)(sub_401740(v10) + 28) = v21;
    v16 = -1;
    if ( v14 >= 0x10 )
      operator delete(v13[0]);
  }
  if ( a6 >= 0 )
  {
    v11 = sub_40DFA0(v12);
    v16 = 5;
    sub_40FB50(&dword_7EBD78, &dword_83FEA0);
    v22 = sub_56FC60(SystemTime.wSecond);
    *(_DWORD *)(sub_401740(v11) + 28) = v22;
    if ( v12[5] >= (void *)0x10 )
      operator delete(v12[0]);
  }
}

// strings: 

//==== fn 20  sub_58DA80 ====

int sub_58DA80()
{
  void *v0; // eax
  int v1; // eax
  void *v2; // esi
  int v3; // ebx
  void *v4; // edx
  void *v5; // eax
  void *v6; // eax
  void *v7; // eax
  void *v8; // eax
  void *v9; // eax
  void *v10; // eax
  int v11; // esi
  _DWORD *v12; // eax
  int v13; // esi
  int v14; // edi
  int v15; // eax
  int v16; // ecx
  _DWORD *v17; // ecx
  int v18; // esi
  int *v19; // esi
  _DWORD *v20; // eax
  int v21; // ecx
  int v22; // ecx
  int v23; // esi
  _DWORD *v24; // eax
  int result; // eax
  int v26; // [esp-8h] [ebp-30h]
  void *v27; // [esp+10h] [ebp-18h] BYREF
  void *v28; // [esp+14h] [ebp-14h] BYREF
  void *v29; // [esp+18h] [ebp-10h]
  int v30; // [esp+24h] [ebp-4h]

  sub_5158A0(5, -1);
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    sub_5169E0();
    atexit(sub_6369F0);
    v30 = -1;
  }
  byte_828DB8 = 1;
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    sub_5169E0();
    atexit(sub_6369F0);
    v30 = -1;
    if ( (dword_828DA4 & 1) == 0 )
    {
      dword_828DA4 |= 1u;
      sub_5169E0();
      atexit(sub_6369F0);
      v30 = -1;
    }
  }
  sub_516910();
  dword_82962C = 32;
  dword_7AD1D8 = 3;
  v0 = operator new(0x204u);
  v28 = v0;
  v30 = 4;
  if ( v0 )
    sub_543850(v0);
  v30 = -1;
  sub_413340();
  v1 = sub_416D90();
  sub_405A80(v1);
  v2 = dword_829B38;
  v3 = dword_83B72C - *((_DWORD *)dword_83BE28 + 276);
  v4 = *(void **)(dword_83D640 + 316);
  v29 = dword_829B38;
  v28 = v4;
  if ( !dword_828DA8 )
  {
    v5 = operator new(0x1A0u);
    v27 = v5;
    v30 = 5;
    if ( v5 )
      sub_50A2E0(v5);
    v30 = -1;
    sub_413340();
    sub_410CB0();
    v2 = v29;
  }
  if ( (int)v2 >= 0 && !dword_83D5E8 )
  {
    v6 = operator new(0x3D4u);
    v27 = v6;
    v30 = 6;
    if ( v6 )
      sub_4EF480((int)v6, v2, v3);
    v30 = -1;
    sub_413340();
  }
  if ( !dword_83D648 )
  {
    v7 = operator new(0x47Cu);
    v27 = v7;
    v30 = 7;
    if ( v7 )
      sub_5667B0(v7, 2);
    v30 = -1;
    sub_413340();
    sub_416E00();
  }
  if ( !dword_83D638 )
  {
    v8 = operator new(0x47Cu);
    v27 = v8;
    v30 = 8;
    if ( v8 )
      sub_566A30(v8);
    v30 = -1;
    sub_413340();
    sub_416D20();
  }
  if ( !dword_83D600 )
  {
    v9 = operator new(0x47Cu);
    v27 = v9;
    v30 = 9;
    if ( v9 )
      sub_566DB0(v9);
    v30 = -1;
    sub_413340();
    sub_416CB0();
  }
  if ( dword_82A0F4 && dword_83D470 )
  {
    if ( dword_83D4B8 )
    {
      *(_BYTE *)(dword_83D4B8 + 428) = 0;
    }
    else
    {
      v10 = operator new(0x1B0u);
      v27 = v10;
      v30 = 10;
      if ( v10 )
        sub_5453F0((int)v10, *(_DWORD *)(dword_83D470 + 284), 0);
      v30 = -1;
      sub_413340();
      sub_40D130();
    }
  }
  if ( dword_83A554 )
  {
    v11 = dword_83A554 + 380;
    v12 = dword_83A558;
    if ( dword_83A558 != *(void **)(dword_83A554 + 380) )
    {
      **((_DWORD **)dword_83A558 + 1) = *(_DWORD *)dword_83A558;
      *(_DWORD *)(*v12 + 4) = v12[1];
      operator delete(v12);
      --*(_DWORD *)(v11 + 4);
    }
  }
  dword_83A554 = dword_83D658;
  if ( dword_83D658 )
  {
    v13 = *(_DWORD *)(dword_83D658 + 380);
    v14 = dword_83D658 + 380;
    v26 = *(_DWORD *)(v13 + 4);
    v28 = &dword_83A554;
    v15 = sub_406B40((char *)v13, v26, (int)&v28);
    v16 = *(_DWORD *)(v14 + 4);
    if ( v16 == 1073741822 )
      std::_Xlength_error(aListTTooLong);
    *(_DWORD *)(v14 + 4) = v16 + 1;
    *(_DWORD *)(v13 + 4) = v15;
    **(_DWORD **)(v15 + 4) = v15;
    dword_83A558 = *(void **)(v13 + 4);
  }
  if ( dword_83A5D8 )
  {
    v17 = dword_83A5DC;
    v18 = dword_83A5D8 + 380;
    if ( dword_83A5DC != *(void **)(dword_83A5D8 + 380) )
    {
      **((_DWORD **)dword_83A5DC + 1) = *(_DWORD *)dword_83A5DC;
      *(_DWORD *)(*v17 + 4) = v17[1];
      operator delete(v17);
      --*(_DWORD *)(v18 + 4);
    }
  }
  dword_83A5D8 = dword_83D640;
  if ( dword_83D640 )
    dword_83A5DC = *(void **)sub_406BA0(&v27, &dword_83A5D8);
  if ( dword_83D5E8 )
  {
    v19 = &dword_83A548;
    do
    {
      if ( *(v19 - 6) == 3 )
      {
        v20 = (_DWORD *)*v19;
        if ( *v19 )
        {
          v21 = *(_DWORD *)(dword_83D5E8 + 968);
          if ( *v20 != v21 )
          {
            *v20 = v21;
            v22 = v19[3];
            if ( v22 )
              (*(void (__thiscall **)(int))(*(_DWORD *)v22 + 32))(v22);
          }
        }
      }
      v19 += 11;
    }
    while ( (int)v19 < (int)&dword_83A5F8 );
  }
  if ( !byte_8295F2 )
  {
    if ( (dword_828D8C & 1) == 0 )
    {
      dword_828D8C |= 1u;
      dword_828D90 = 0;
      dword_828D9C = 0;
      byte_828DA0 = 0;
      atexit(nullsub_4);
    }
    sub_5246C0();
  }
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    v30 = 11;
    sub_5169E0();
    atexit(sub_6369F0);
    v30 = -1;
  }
  sub_516B30();
  if ( dword_83D478 )
  {
    sub_54A790(dword_83D478);
    if ( dword_83D478 )
    {
      v23 = dword_83D478 + 380;
      v24 = dword_83D47C;
      if ( dword_83D47C != *(void **)(dword_83D478 + 380) )
      {
        **((_DWORD **)dword_83D47C + 1) = *(_DWORD *)dword_83D47C;
        *(_DWORD *)(*v24 + 4) = v24[1];
        operator delete(v24);
        --*(_DWORD *)(v23 + 4);
      }
    }
    dword_83D478 = 0;
  }
  (*(void (__thiscall **)(int, int))(*(_DWORD *)dword_83D21C + 28))(dword_83D21C, (dword_82A220 << 8) / 32);
  result = (*(int (__thiscall **)(int))(*(_DWORD *)dword_83D21C + 8))(dword_83D21C);
  dword_829624 = 0x40000;
  return result;
}

// strings: list<T> too long | sub_5158A0: ogg | sub_5158A0: wav | sub_406BA0: list<T> too long

//==== fn 34  sub_56A900 ====

HINSTANCE __fastcall sub_56A900(const CHAR *lpDirectory, const CHAR *lpParameters, LPCSTR lpFile)
{
  const CHAR *v3; // eax

  v3 = lpFile;
  if ( *((_DWORD *)lpDirectory + 5) >= 0x10u )
    lpDirectory = *(const CHAR **)lpDirectory;
  if ( *((_DWORD *)lpParameters + 5) >= 0x10u )
    lpParameters = *(const CHAR **)lpParameters;
  if ( *((_DWORD *)lpFile + 5) >= 0x10u )
    v3 = *(const CHAR **)lpFile;
  return ShellExecuteA(0, 0, v3, lpParameters, lpDirectory, 5);
}

// strings: 

//==== fn 14  sub_58D920 ====

int sub_58D920()
{
  int result; // eax

  result = sub_401740(&dword_7D90CC);
  *(_DWORD *)(result + 28) = 0;
  return result;
}

// strings: 

//==== fn 17  sub_58D980 ====

void __stdcall sub_58D980(void *a1, int a2, int a3, int a4, int a5, unsigned int a6, int a7)
{
  sub_40B1A0(&dword_7D9238, &dword_83FE60);
  sub_401D30(&a1, 0, -1);
  *(_DWORD *)(sub_401740(&dword_7D90E8) + 28) = 1;
  if ( a6 >= 0x10 )
    operator delete(a1);
}

// strings: sub_401D30: invalid string position | sub_401D30: string too long

//==== fn 308  sub_589BF0 ====

int __userpurge sub_589BF0@<eax>(int a1@<eax>, char a2, int a3, int a4, int a5, int a6, char a7)
{
  int v7; // ebx
  char v8; // si
  int result; // eax
  int v11; // eax
  int v12; // ebx
  int v13; // edi
  int v14; // eax
  int v15; // ecx
  int v16; // eax
  int v17; // ecx
  bool v18; // zf
  _DWORD *v19; // eax
  int v20; // esi
  int v21; // esi

  v7 = a4;
  v8 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v8);
  if ( a3 == 1 )
    a4 = 1;
  else
    a4 = 3 * (unsigned __int16)a3 / 5;
  v11 = sub_401740(&dword_7DDDB0);
  *(_DWORD *)(v11 + 28) = a4;
  v12 = (v7 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7DDDCC) + 28) = v12;
  v13 = (a1 << 16) / 360;
  v14 = sub_401740(&dword_7DDDE8);
  v15 = a5;
  *(_DWORD *)(v14 + 28) = v13;
  a4 = (v15 << 16) / 360;
  v16 = sub_401740(&dword_7DDE04);
  v17 = a6;
  *(_DWORD *)(v16 + 28) = a4;
  a5 = (v17 << 16) / 360;
  result = sub_401740(&dword_7DDE20);
  v18 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = a5;
  if ( v18 )
  {
    if ( a7 )
    {
      if ( a3 == 1 )
        v21 = 1;
      else
        v21 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      return sub_4F92F0(v21, v12, v13, a4);
    }
    else
    {
      v19 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v19);
      if ( a3 == 1 )
        v20 = 1;
      else
        v20 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      return sub_4F77C0(v20, v12, v13, a4, a5);
    }
  }
  return result;
}

// strings: 

//==== fn 305  sub_58A090 ====

int __userpurge sub_58A090@<eax>(int a1@<eax>, char a2, int a3, int a4, char a5)
{
  char v5; // si
  int result; // eax
  int v8; // esi
  int v9; // eax
  int v10; // ecx
  int v11; // esi
  int v12; // edi
  bool v13; // zf
  _DWORD *v14; // eax
  int v15; // ebx
  int v16; // ebx

  v5 = a2;
  if ( !(unsigned __int8)sub_40FFB0(a2) )
    return nullsub_1();
  sub_40FF30(v5);
  if ( a3 == 1 )
    v8 = 1;
  else
    v8 = 3 * (unsigned __int16)a3 / 5;
  v9 = sub_401740(&dword_7DDD5C);
  v10 = a4;
  *(_DWORD *)(v9 + 28) = v8;
  v11 = (v10 << 16) / 360;
  *(_DWORD *)(sub_401740(&dword_7DDD78) + 28) = v11;
  v12 = (a1 << 16) / 360;
  result = sub_401740(&dword_7DDD94);
  v13 = byte_8295ED == 0;
  *(_DWORD *)(result + 28) = v12;
  if ( v13 )
  {
    if ( a5 )
    {
      if ( a3 == 1 )
        v16 = 1;
      else
        v16 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      return sub_4F93F0(v16, v11);
    }
    else
    {
      v14 = (_DWORD *)sub_410590(&a2);
      sub_4F81E0(*v14);
      if ( a3 == 1 )
        v15 = 1;
      else
        v15 = 3 * (unsigned __int16)a3 / 5;
      sub_410590(&a2);
      return sub_4F7B40(v15, v11, v12);
    }
  }
  return result;
}

// strings: 

//==== fn 62  sub_58EE60 ====

int __stdcall sub_58EE60(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9)
{
  char *v9; // edi
  _DWORD v11[9]; // [esp+Ch] [ebp-30h] BYREF
  int v12; // [esp+38h] [ebp-4h]

  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v12 = -1;
  }
  sub_55B1F0(&dword_82947C);
  v9 = (char *)dword_83BDE8 + 156 * a1;
  if ( (dword_829478 & 1) == 0 )
  {
    dword_829478 |= 1u;
    sub_559FB0();
    atexit(sub_636A00);
    v12 = -1;
  }
  sub_55C1C0(&dword_82947C, v9 + 88, *((_DWORD *)v9 + 29), 0);
  v11[0] = a2;
  v11[1] = a3;
  v11[2] = a4;
  v11[3] = a5;
  v11[4] = a6;
  v11[5] = a7;
  v11[6] = a8;
  v11[7] = a9;
  return sub_4E4600(v11);
}

// strings: sub_55C1C0: bin | sub_55B1F0: pwC | sub_55B1F0: Save\Script.dat | sub_55B1F0: pwC | sub_55B1F0: pwC

//==== fn 31  sub_56B090 ====

void __userpurge sub_56B090(int a1@<edi>, void *a2, int a3, int a4, int a5, int a6, unsigned int a7, int a8)
{
  _DWORD *v8; // eax
  int v9; // esi
  volatile signed __int32 *v10; // esi
  int v11; // [esp+Ch] [ebp-18h]

  if ( !dword_83D258[2 * a1] )
  {
    v8 = operator new(0x10u);
    v9 = (int)v8;
    if ( v8 )
    {
      *v8 = 0;
      v8[1] = 0;
      v8[2] = 0;
      sub_56BC60(v8, &a2);
    }
    else
    {
      v9 = 0;
    }
    sub_42C9A0(v9);
    nullsub_1();
    dword_83D258[2 * a1] = v9;
    v10 = (volatile signed __int32 *)dword_83D25C[2 * a1];
    dword_83D25C[2 * a1] = v11;
    if ( v10 )
    {
      if ( !_InterlockedExchangeAdd(v10 + 1, 0xFFFFFFFF) )
      {
        (*(void (__thiscall **)(volatile signed __int32 *))(*v10 + 4))(v10);
        if ( !_InterlockedExchangeAdd(v10 + 2, 0xFFFFFFFF) )
          (*(void (__thiscall **)(volatile signed __int32 *))(*v10 + 8))(v10);
      }
    }
  }
  if ( a7 >= 0x10 )
    operator delete(a2);
}

// strings: sub_56BC60: pwC | sub_56BC60: pwC | ??2@YAPAXI@Z: bad allocation

//==== fn 25  sub_50C670 ====

void __stdcall sub_50C670(char a1)
{
  if ( !a1 || dword_82A0D4 )
  {
    if ( (dword_829478 & 1) == 0 )
    {
      dword_829478 |= 1u;
      sub_559FB0();
      atexit(sub_636A00);
    }
    if ( (int)sub_553220(0, 0, 0) > 0 )
    {
      dword_829568 = dword_829B4C;
      dword_82962C = 256;
      dword_829620 = 0;
      dword_829624 = 1;
    }
  }
}

// strings: sub_553220: %sSave\Save%03d.dat | sub_553220: pwC | sub_553220: pwC | sub_553220: pwC

//==== fn 428  sub_56B320 ====

int __usercall sub_56B320@<eax>(int a1@<eax>)
{
  return sub_56B2A0(a1);
}

// strings: 

//==== fn 19  sub_58DFB0 ====

int sub_58DFB0()
{
  void *v0; // ebx
  void *v1; // eax
  void *v2; // eax
  void *v3; // eax
  void *v4; // eax
  void *v5; // eax
  void *v6; // eax
  int v7; // esi
  _DWORD *v8; // eax
  int v9; // esi
  int v10; // edi
  int v11; // eax
  int v12; // ecx
  _DWORD *v13; // eax
  int v14; // esi
  int *v15; // esi
  _DWORD *v16; // eax
  int v17; // ecx
  int v18; // ecx
  int v19; // esi
  _DWORD *v20; // eax
  int result; // eax
  int v22; // [esp-8h] [ebp-28h]
  void *v23; // [esp+Ch] [ebp-14h] BYREF
  int v24; // [esp+10h] [ebp-10h] BYREF
  int v25; // [esp+1Ch] [ebp-4h]

  sub_5158A0(4, -1);
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    sub_5169E0();
    atexit(sub_6369F0);
    v25 = -1;
  }
  byte_828DB8 = 1;
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    sub_5169E0();
    atexit(sub_6369F0);
    v25 = -1;
    if ( (dword_828DA4 & 1) == 0 )
    {
      dword_828DA4 |= 1u;
      sub_5169E0();
      atexit(sub_6369F0);
      v25 = -1;
    }
  }
  sub_516910();
  dword_82962C = 32;
  dword_7AD1D8 = 2;
  sub_57DC80(-1);
  if ( dword_829B64 < 15 || dword_829B64 >= dword_83B79C + 15 )
    dword_829B64 = 15;
  v0 = dword_829B34;
  dword_829600 = 0;
  v24 = dword_83B79C;
  if ( !dword_828DA8 )
  {
    v1 = operator new(0x1A0u);
    v23 = v1;
    v25 = 5;
    if ( v1 )
      sub_50A2E0(v1);
    v25 = -1;
    sub_413340();
    sub_410CB0();
  }
  if ( (int)v0 >= 0 && !dword_83D5E8 )
  {
    v2 = operator new(0x3D4u);
    v23 = v2;
    v25 = 6;
    if ( v2 )
      sub_4EF480((int)v2, v0, v24);
    v25 = -1;
    sub_413340();
  }
  if ( !dword_83D648 )
  {
    v3 = operator new(0x47Cu);
    v23 = v3;
    v25 = 7;
    if ( v3 )
      sub_5667B0(v3, 1);
    v25 = -1;
    sub_413340();
    sub_416E00();
  }
  if ( !dword_83D638 )
  {
    v4 = operator new(0x47Cu);
    v23 = v4;
    v25 = 8;
    if ( v4 )
      sub_566A30(v4);
    v25 = -1;
    sub_413340();
    sub_416D20();
  }
  if ( !dword_83D600 )
  {
    v5 = operator new(0x47Cu);
    v23 = v5;
    v25 = 9;
    if ( v5 )
      sub_566DB0(v5);
    v25 = -1;
    sub_413340();
    sub_416CB0();
  }
  if ( dword_82A0F4 && dword_83D470 )
  {
    if ( dword_83D4B8 )
    {
      *(_BYTE *)(dword_83D4B8 + 428) = 0;
    }
    else
    {
      v6 = operator new(0x1B0u);
      v23 = v6;
      v25 = 10;
      if ( v6 )
        sub_5453F0((int)v6, *(_DWORD *)(dword_83D470 + 284), 0);
      v25 = -1;
      sub_413340();
      sub_40D130();
    }
  }
  if ( dword_83A554 )
  {
    v7 = dword_83A554 + 380;
    v8 = dword_83A558;
    if ( dword_83A558 != *(void **)(dword_83A554 + 380) )
    {
      **((_DWORD **)dword_83A558 + 1) = *(_DWORD *)dword_83A558;
      *(_DWORD *)(*v8 + 4) = v8[1];
      operator delete(v8);
      --*(_DWORD *)(v7 + 4);
    }
  }
  dword_83A554 = dword_83D658;
  if ( dword_83D658 )
  {
    v9 = *(_DWORD *)(dword_83D658 + 380);
    v10 = dword_83D658 + 380;
    v22 = *(_DWORD *)(v9 + 4);
    v24 = (int)&dword_83A554;
    v11 = sub_406B40((char *)v9, v22, (int)&v24);
    v12 = *(_DWORD *)(v10 + 4);
    if ( v12 == 1073741822 )
      std::_Xlength_error(aListTTooLong);
    *(_DWORD *)(v10 + 4) = v12 + 1;
    *(_DWORD *)(v9 + 4) = v11;
    **(_DWORD **)(v11 + 4) = v11;
    dword_83A558 = *(void **)(v9 + 4);
  }
  if ( dword_83A5D8 )
  {
    v13 = dword_83A5DC;
    v14 = dword_83A5D8 + 380;
    if ( dword_83A5DC != *(void **)(dword_83A5D8 + 380) )
    {
      **((_DWORD **)dword_83A5DC + 1) = *(_DWORD *)dword_83A5DC;
      *(_DWORD *)(*v13 + 4) = v13[1];
      operator delete(v13);
      --*(_DWORD *)(v14 + 4);
    }
  }
  dword_83A5D8 = dword_83D640;
  if ( dword_83D640 )
    dword_83A5DC = *(void **)sub_406BA0(&v23, &dword_83A5D8);
  if ( dword_83D5E8 )
  {
    v15 = &dword_83A548;
    do
    {
      if ( *(v15 - 6) == 2 )
      {
        v16 = (_DWORD *)*v15;
        if ( *v15 )
        {
          v17 = *(_DWORD *)(dword_83D5E8 + 968);
          if ( *v16 != v17 )
          {
            *v16 = v17;
            v18 = v15[3];
            if ( v18 )
              (*(void (__thiscall **)(int))(*(_DWORD *)v18 + 32))(v18);
          }
        }
      }
      v15 += 11;
    }
    while ( (int)v15 < (int)&dword_83A5F8 );
  }
  if ( !byte_8295F2 )
  {
    if ( (dword_828D8C & 1) == 0 )
    {
      dword_828D8C |= 1u;
      dword_828D90 = 0;
      dword_828D9C = 0;
      byte_828DA0 = 0;
      atexit(nullsub_4);
    }
    sub_5246C0();
  }
  if ( (dword_828DA4 & 1) == 0 )
  {
    dword_828DA4 |= 1u;
    v25 = 11;
    sub_5169E0();
    atexit(sub_6369F0);
    v25 = -1;
  }
  sub_516B30();
  if ( dword_83D478 )
  {
    sub_54A790(dword_83D478);
    if ( dword_83D478 )
    {
      v19 = dword_83D478 + 380;
      v20 = dword_83D47C;
      if ( dword_83D47C != *(void **)(dword_83D478 + 380) )
      {
        **((_DWORD **)dword_83D47C + 1) = *(_DWORD *)dword_83D47C;
        *(_DWORD *)(*v20 + 4) = v20[1];
        operator delete(v20);
        --*(_DWORD *)(v19 + 4);
      }
    }
    dword_83D478 = 0;
  }
  (*(void (__thiscall **)(int, int))(*(_DWORD *)dword_83D21C + 28))(dword_83D21C, (dword_82A220 << 8) / 32);
  result = (*(int (__thiscall **)(int))(*(_DWORD *)dword_83D21C + 8))(dword_83D21C);
  dword_829624 = 0x40000;
  return result;
}

// strings: list<T> too long | sub_5158A0: ogg | sub_5158A0: wav | sub_406BA0: list<T> too long | sub_5667B0: `m@

//==== fn 183  sub_5102F0 ====

int __thiscall sub_5102F0(void *this, int a2, int a3, int a4, char a5)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_520700(this, a4);
  if ( !byte_8295ED )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 4;
    }
  }
  return result;
}

// strings: 

//==== fn 184  sub_5102A0 ====

int __thiscall sub_5102A0(void *this, int a2, int a3, int a4, char a5)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_5204F0(this, a4);
  if ( !byte_8295ED )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 5;
    }
  }
  return result;
}

// strings: 

//==== fn 185  sub_510250 ====

int __thiscall sub_510250(void *this, int a2, int a3, int a4, char a5)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_5202E0(this, a4);
  if ( !byte_8295ED )
  {
    if ( a5 )
    {
      dword_829624 = 128;
      dword_829550 = 6;
    }
  }
  return result;
}

// strings: 

//==== fn 186  sub_510200 ====

int __thiscall sub_510200(void *this, int a2, int a3, char a4)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_5200E0(this, a3);
  if ( !byte_8295ED )
  {
    if ( a4 )
    {
      dword_829624 = 128;
      dword_829550 = 7;
    }
  }
  return result;
}

// strings: 

//==== fn 187  sub_5101B0 ====

int __thiscall sub_5101B0(void *this, int a2, int a3, char a4)
{
  int result; // eax

  if ( (dword_829524 & 1) == 0 )
    dword_829524 |= 1u;
  result = sub_51FEE0(this, a3);
  if ( !byte_8295ED )
  {
    if ( a4 )
    {
      dword_829624 = 128;
      dword_829550 = 8;
    }
  }
  return result;
}

// strings: 