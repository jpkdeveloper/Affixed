from collections import Counter

# for substring_size in range(2, 5):
substring_size = 3
words = list()
common_words = set()
substrings = set()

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

num_difficulties = 3
files = list()
for i in range(num_difficulties):
    files.append(open('WordData{}.json'.format(i), 'w'))

for file in files:
    file.write('[\n')

for i in range(total_substrings):
    (substring, difficulty) = substrings_by_difficulty[i]
    answer_count = substring_count[substring]
    file = files[int(i / (total_substrings / num_difficulties))]
    file.write('\t{\n')
    file.write('\t\t"Substring": "{}",\n'.format(substring))
    file.write('\t\t"Difficulty": "{}",\n'.format(difficulty))
    file.write('\t\t"Answers": [\n')
    for j, word in enumerate(words_with_substring[substring]):
        file.write('\t\t\t"{}"'.format(word))
        if j < answer_count - 1:
            file.write(',')
        file.write('\n')
    file.write('\t\t]\n\t},\n')

for file in files:
    file.write(']\n')
