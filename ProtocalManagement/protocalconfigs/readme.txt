
1. SIOT1.5.3版本开始，ProtocalConfig文件夹下的.json文件以驱动包形式进行管理

2. SIOT开发版出厂带上驱动包以及相关驱动包的 ProtocalConfig\\xxx.json文件，相关文件已迁移到代码目录[...\\base\\SIOTExplorer]文件夹下

3. 每次打包若是需要更新驱动包，则将对应驱动包更新到[...\\base\\SIOTExplorer\\plugins]文件夹下，并将驱动包里面的{协议名}.json文件放到[...\\base\\SIOTExplorer\\ProtocalConfigs]文件夹下

4. 出厂若是需要删除驱动包，则将[...\\base\\SIOTExplorer\\plugins]文件夹下对应驱动包删除，并删除[...\\base\\SIOTExplorer\\ProtocalConfigs]文件夹下的{协议名}.json文件