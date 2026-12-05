.PHONY: check restore test

restore:
	dotnet restore OuterLoop.Consumer.Sample.sln

check: restore
	dotnet format OuterLoop.Consumer.Sample.sln --verify-no-changes
	dotnet build OuterLoop.Consumer.Sample.sln -c Release --no-restore -warnaserror
	dotnet test OuterLoop.Consumer.Sample.sln -c Release --no-restore /p:CollectCoverage=true /p:Threshold=80 /p:ThresholdType=line
	dotnet test OuterLoop.Consumer.Sample.sln -c Release --no-restore /p:CollectCoverage=true /p:Threshold=75 /p:ThresholdType=branch

test: restore
	dotnet test OuterLoop.Consumer.Sample.sln -c Release
