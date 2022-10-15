from collections import Counter

for substring_size in range(2, 5):
    words = list()
    substrings = set()

    with open('words.txt', 'r') as file:
        for line in file:
            word = line.rstrip()
            if word.isascii() and word.isprintable() and len(word) > substring_size:
                words.append(word)

    for word in words:
        for i in range(0, len(word)-substring_size):
            substrings.add(word[i:i+substring_size])

    substring_count = Counter()
    words_with_substring = {}

    for substring in substrings:
        words_with_substring[substring] = list()
        for word in words:
            if substring in word:
                words_with_substring[substring].append(word)
                substring_count[substring] += 1

    with open('substrings_{}.json'.format(substring_size), 'w') as file:
        file.write('[\n')
        total_substrings = len(substrings)
        for i, (substring, answer_count) in enumerate(substring_count.most_common()):
            file.write('\t{\n')
            file.write('\t\t"substring": "{}",\n'.format(substring))
            file.write('\t\t"answer_count": "{}",\n'.format(answer_count))
            file.write('\t\t"answers": [\n')
            for j, word in enumerate(words_with_substring[substring]):
                file.write('\t\t\t"{}"'.format(word))
                if j < answer_count - 1:
                    file.write(',')
                file.write('\n')
            file.write('\t\t]\n')
            file.write('\t}')
            if i < total_substrings - 1:
                file.write(',')
            file.write('\n')
        file.write(']')
