import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;
import java.util.stream.Collectors;
import java.util.stream.Stream;

public class FileProcessor {
    public static void main(String[] args) {
        try (Stream<String> stream = Files.lines(Path.of("data.txt"))) {
            List<String> lines = stream
                    .parallel()
                    .map(String::toUpperCase)
                    .collect(Collectors.toList());

            System.out.println("Lines processed: " + lines.size());
        } catch (IOException e) {
            System.err.println("Falha ao ler data.txt: " + e.getMessage());
        }
    }
}
