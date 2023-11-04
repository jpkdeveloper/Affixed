from collections import Counter
import zipfile
import string
import shutil
import os

# for substring_size in range(2, 5):
substring_size = 3
num_difficulties = 3
words = list()
common_words = set()
substrings = set()

base_dir = os.getcwd()
data_path = os.path.join(base_dir, 'data')
substrings_path = os.path.join(data_path, 'substrings')

with open('words.txt', 'r') as file:
    for line in file:
        word = line.rstrip()
        if word.isascii() and word.isprintable() and len(word) > substring_size:
            words.append(word)

with open('CommonWords.txt', 'r') as file:
    for line in file:
        word = line.rstrip()
        if word.isascii() and word.isprintable() and len(word) > substring_size:
            common_words.add(word)

for word in words:
    for i in range(0, len(word)-substring_size):
        substrings.add(word[i:i+substring_size])

difficulty = Counter()
substring_count = Counter()
words_with_substring = Counter()

for substring in substrings:
    difficulty[substring] = 0
    words_with_substring[substring] = list()
    for word in words:
        if substring in word:
            words_with_substring[substring].append(word)
            substring_count[substring] += 1
            if word in common_words:
                if word.startswith(substring):
                    difficulty[substring] += 50
                if word[1:].startswith(substring):
                    difficulty[substring] += 35
                elif word.endswith(substring):
                    difficulty[substring] += 20
                else:
                    difficulty[substring] += 15
            else:
                if word.startswith(substring):
                    difficulty[substring] += 5
                elif word[1:].startswith(substring):
                    difficulty[substring] += 4
                elif word.endswith(substring):
                    difficulty[substring] += 2
                else:
                    difficulty[substring] += 1

substrings_by_difficulty = difficulty.most_common()
total_substrings = len(substrings_by_difficulty)
for i, (substring, difficulty) in enumerate(substrings_by_difficulty):
    if difficulty < 100:
        total_substrings = i
        break

if os.path.exists('data'):
    shutil.rmtree('data')

os.makedirs(substrings_path)

difficulty_strings = {}
for i in range(num_difficulties):
    difficulty_strings[i] = list()

os.chdir(substrings_path)
for i in range(total_substrings):
    (substring, difficulty) = substrings_by_difficulty[i]
    answer_count = substring_count[substring]
    difficulty_idx = int(i / (total_substrings / num_difficulties))
    difficulty_strings[difficulty_idx].append(substring)
    json_file_name = f'{substring}_.json'
    with open(json_file_name, 'w') as f:
        f.write('{\n')
        f.write(f'\t"substring": "{substring}",\n')
        f.write(f'\t"difficulty": "{difficulty}",\n')
        f.write(f'\t"answers": [\n')
        for j, word in enumerate(words_with_substring[substring]):
            f.write(f'\t\t"{word}"')
            if j < answer_count - 1:
                f.write(',')
            f.write('\n')
        f.write('\t]\n')
        f.write('}')

    # zip_file_name = f'{substring}_.zip'
    # with zipfile.ZipFile(zip_file_name, 'w', zipfile.ZIP_DEFLATED, compresslevel=9) as f:
    #     f.write(json_file_name, arcname=json_file_name)
    # os.remove(json_file_name)

os.chdir(data_path)
for i in range(num_difficulties):
    json_file_name = f'difficulty_{i}.json'
    with open(json_file_name, 'w') as f:
        f.write('{\n')
        f.write(f'\t"difficulty": "{i}",\n')
        f.write('\t"substrings": [\n')
        for j, substring in enumerate(difficulty_strings[i]):
            f.write(f'\t\t"{substring}"')
            if j < len(difficulty_strings[i]) - 1:
                f.write(',')
            f.write('\n')
        f.write('\t]\n')
        f.write('}')

    # zip_file_name = f'difficulty_{i}.zip'
    # with zipfile.ZipFile(zip_file_name, 'w', zipfile.ZIP_DEFLATED, compresslevel=9) as f:
    #     f.write(json_file_name, arcname=json_file_name)
    # os.remove(json_file_name)
