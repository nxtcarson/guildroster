# Guild Roster Builder

A console application that allows a Guild Master to build a character roster using loops and lists in C#.

## How the App Works

• **Do/While Loop**: Uses a do/while loop to guarantee at least one character entry prompt, ensuring the Guild Master can always add at least one character to the roster.

• **Input Validation**: Handles blank or whitespace-only input gracefully by re-prompting the user without adding invalid entries to the roster.

• **Console Clearing**: Automatically clears the console after each character entry to maintain a clean, tidy user interface throughout the process.

• **User Choice Handling**: After each character addition, prompts the Guild Master to either add another character (A) or finish and display the final roster (F), with input normalization for case-insensitive responses.

• **Numbered Final Display**: Presents the completed guild roster in a clean, numbered format starting from 1, along with a total member count.

## While vs Do/While in Real Applications

**Do/While** is preferred when you need to guarantee at least one execution of the loop body, such as:
- Menu systems that must display at least once
- Input validation where you need at least one attempt
- Game loops that must run at least one iteration
- Setup processes that require at least one configuration step

**While** is better when the condition should be checked before any execution, such as:
- Processing data that might be empty
- Reading from files that might not exist
- Iterating through collections that could be null
- Conditional operations that might not need to run at all

## Testing Results

✅ **Valid Names Test**: Successfully entered 3+ character names, all displayed correctly with proper numbering  
✅ **Blank Input Test**: Handled empty and whitespace-only inputs gracefully with re-prompting, no crashes  
✅ **Case Sensitivity Test**: Accepted both uppercase and lowercase choices (A/a, F/f) correctly  
✅ **Single Entry Test**: Works correctly when finishing immediately after the first character entry  
✅ **Special Characters Test**: Handles names with special characters, spaces, and various Unicode characters properly  

## Screenshot

![Guild Roster Output](screenshot.png)

*Final roster output showing numbered character list with total count*

## Technical Implementation

- **Language**: C# (.NET Framework 4.7.2)
- **Loop Type**: Do/While for guaranteed execution
- **Data Structure**: List&lt;string&gt; for dynamic character storage
- **Input Handling**: Trim() and ToLower() for normalized user input
- **Console Management**: Console.Clear() for UI cleanliness
