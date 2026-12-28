using System;
using System.IO;
using System.Globalization;
using UnityEngine;

public static class SaveDataManager
{
    // デフォルトのセーブファイル名（拡張子なし）
    private const string DefaultFileName = "save";

    // 保存する世代数（最新を含む）
    private const int GenerationCount = 3;

    // セーブファイルのパスを取得する
    private static string GetFilePath(
        string fileName,
        int generation = 0)
    {
        string suffix = generation == 0
            ? ""
            : $".{generation}";

        return Path.Combine(
            Application.persistentDataPath,
            $"{fileName}{suffix}.json"
        );
    }

    // セーブデータが存在するか確認する
    public static bool Exists(
        string fileName = DefaultFileName)
    {
        for (int i = 0; i < GenerationCount; i++)
        {
            if (File.Exists(GetFilePath(fileName, i)))
            {
                return true;
            }
        }

        return false;
    }

    // セーブデータを保存する
    public static void Save(
        SaveData saveData,
        string fileName = DefaultFileName)
    {
        string currentPath = GetFilePath(fileName);
        string backup1Path = GetFilePath(fileName, 1);
        string backup2Path = GetFilePath(fileName, 2);

        string tempPath = Path.Combine(
            Application.persistentDataPath,
            $"{fileName}.tmp"
        );

        // 保存対象の妥当性を確認する
        Validate(saveData);

        try
        {
            // 一時ファイルに書き込む
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(tempPath, json);

            // 書き込んだデータを読み込んで確認する
            SaveData writtenData = ReadFile(tempPath);

            if (JsonUtility.ToJson(writtenData) !=
                JsonUtility.ToJson(saveData))
            {
                throw new IOException("書き込み内容が一致しません");
            }

            if (File.Exists(currentPath))
            {
                // 現在の最新データが正常か確認する
                bool currentIsValid = TryReadFile(
                    currentPath, out _
                );

                if (currentIsValid)
                {
                    // 正常なバックアップだけを次の世代へ移す
                    if (TryReadFile(backup1Path, out _))
                    {
                        File.Copy(
                            backup1Path,
                            backup2Path,
                            true
                        );
                    }

                    // 最新データを置き換え、旧データを保存する
                    File.Replace(
                        tempPath,
                        currentPath,
                        backup1Path
                    );
                }
                else
                {
                    // 破損した最新データでバックアップを上書きしない
                    File.Replace(
                        tempPath,
                        currentPath,
                        null
                    );
                }
            }
            else
            {
                // 初回保存
                File.Move(tempPath, currentPath);
            }

            Debug.Log($"[Save] 保存完了: {currentPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] 保存失敗: {e.Message}");
            throw;
        }
    }

    // セーブデータを読み込む
    public static SaveData Load(
        string fileName = DefaultFileName)
    {
        // 最新世代から順に読み込む
        for (int i = 0; i < GenerationCount; i++)
        {
            string path = GetFilePath(fileName, i);

            if (TryReadFile(path, out SaveData saveData))
            {
                if (i == 0)
                {
                    Debug.Log($"[Save] 読み込み完了: {path}");
                }
                else
                {
                    Debug.LogWarning(
                        $"[Save] {i}世代前のデータから復旧: {path}"
                    );
                }

                return saveData;
            }
        }

        // 読み込み可能なデータが存在しない
        throw new IOException(
            "正常なセーブデータが存在しません"
        );
    }

    // ファイルの読み込みを試みる
    private static bool TryReadFile(
        string path,
        out SaveData saveData)
    {
        saveData = null;

        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            saveData = ReadFile(path);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                $"[Save] 読み込み失敗: {path} / {e.Message}"
            );

            return false;
        }
    }

    // ファイルを読み込む
    private static SaveData ReadFile(string path)
    {
        string json = File.ReadAllText(path);

        SaveData saveData =
            JsonUtility.FromJson<SaveData>(json);

        Validate(saveData);

        return saveData;
    }

    // セーブデータの妥当性を確認する
    private static void Validate(SaveData saveData)
    {
        if (saveData == null)
            throw new InvalidDataException("セーブデータがありません");

        if (saveData.totalSteps < 0)
            throw new InvalidDataException("累積歩数が不正です");

        if (saveData.dailySteps == null)
            throw new InvalidDataException("日別歩数データがありません");

        var dates = new System.Collections.Generic.HashSet<string>();

        foreach (var dailyStep in saveData.dailySteps)
        {
            if (dailyStep == null)
                throw new InvalidDataException("日別歩数データが不正です");

            // 日付形式の確認
            if (!DateTime.TryParseExact(
                    dailyStep.date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _))
            {
                throw new InvalidDataException("日付が不正です");
            }

            // 歩数の確認
            if (dailyStep.importedSteps < 0)
                throw new InvalidDataException("日別歩数が不正です");

            // 日付の重複確認
            if (!dates.Add(dailyStep.date))
                throw new InvalidDataException("日付が重複しています");
        }
    }

}